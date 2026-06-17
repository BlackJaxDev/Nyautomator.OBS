using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    /// <summary>
    /// Scans the local machine and local network for active OBS WebSocket servers
    /// that are not already in the configuration or actively connected.
    /// </summary>
    public static class OBSDiscovery
    {
        /// <summary>OBS WebSocket v5 default port (built-in since OBS 28+).</summary>
        private const int DefaultPortV5 = 4455;
        /// <summary>Legacy OBS WebSocket v4 port.</summary>
        private const int LegacyPortV4 = 4444;

        private static readonly int[] LocalhostPorts = [DefaultPortV5, LegacyPortV4];
        private static readonly TimeSpan TcpProbeTimeout = TimeSpan.FromMilliseconds(300);
        private static readonly TimeSpan WsVerifyTimeout = TimeSpan.FromSeconds(2);

        /// <summary>Result for a single discovered OBS WebSocket endpoint.</summary>
        public class DiscoveredOBS
        {
            public string Url { get; set; } = string.Empty;
            /// <summary>Whether the endpoint requires authentication (password).</summary>
            public bool RequiresAuth { get; set; }
            /// <summary>The OBS WebSocket RPC version reported in the Hello message.</summary>
            public int? RpcVersion { get; set; }
            /// <summary>Whether this endpoint is already in the saved configuration.</summary>
            public bool AlreadyConfigured { get; set; }
            /// <summary>Whether there's already an active connection to this endpoint.</summary>
            public bool AlreadyConnected { get; set; }
        }

        /// <summary>
        /// Scans localhost and the local subnet for OBS WebSocket servers.
        /// Returns all verified endpoints with their status relative to config and active connections.
        /// </summary>
        /// <param name="scanSubnet">If true, also scans the local /24 subnet. Defaults to false (localhost only).</param>
        /// <param name="extraPorts">Any additional ports to probe beyond the defaults.</param>
        public static async Task<List<DiscoveredOBS>> ScanAsync(
            bool scanSubnet = false,
            int[]? extraPorts = null,
            IEnumerable<OBSConnection>? configuredConnections = null)
        {
            var candidates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var results = new List<DiscoveredOBS>();

            // Build port list
            var ports = new HashSet<int>(LocalhostPorts);
            if (extraPorts != null)
                foreach (var p in extraPorts)
                    ports.Add(p);

            // Phase 1: Probe localhost on all ports
            var localhostTargets = ports.Select(p => ("127.0.0.1", p)).ToList();
            var openLocal = await ProbePortsAsync(localhostTargets);
            foreach (var (ip, port) in openLocal)
                candidates.Add($"ws://{ip}:{port}");

            // Phase 2: Optionally scan the local subnet
            if (scanSubnet)
            {
                var subnetTargets = GetLocalSubnetTargets(DefaultPortV5);
                var openSubnet = await ProbePortsAsync(subnetTargets);
                foreach (var (ip, port) in openSubnet)
                    candidates.Add($"ws://{ip}:{port}");
            }

            if (candidates.Count == 0)
                return results;

            // Phase 3: Verify each candidate with a WebSocket Hello handshake
            var tasks = candidates.Select(url => VerifyObsWebSocketAsync(url));
            var verified = await Task.WhenAll(tasks);

            // Build the configured/connected lookups
            var configuredUrls = GetConfiguredUrls(configuredConnections);
            var connectedUrls = GetConnectedUrls();

            foreach (var v in verified)
            {
                if (v == null) continue;
                v.AlreadyConfigured = configuredUrls.Contains(NormalizeUrl(v.Url));
                v.AlreadyConnected = connectedUrls.Contains(NormalizeUrl(v.Url));
                results.Add(v);
            }

            return [.. results.OrderBy(r => r.AlreadyConnected)
                          .ThenBy(r => r.AlreadyConfigured)
                          .ThenBy(r => r.Url)];
        }

        /// <summary>
        /// Quick TCP connect probe to check if a port is open.
        /// Returns the subset of (ip, port) pairs that responded.
        /// </summary>
        private static async Task<List<(string ip, int port)>> ProbePortsAsync(List<(string ip, int port)> targets)
        {
            var open = new List<(string, int)>();
            var tasks = targets.Select(async t =>
            {
                if (await IsTcpPortOpenAsync(t.ip, t.port))
                    return t;
                return default;
            });

            var probed = await Task.WhenAll(tasks);
            foreach (var t in probed)
                if (t != default)
                    open.Add(t);
            
            return open;
        }

        private static async Task<bool> IsTcpPortOpenAsync(string ip, int port)
        {
            try
            {
                using var tcp = new TcpClient();
                var connectTask = tcp.ConnectAsync(ip, port);
                if (await Task.WhenAny(connectTask, Task.Delay(TcpProbeTimeout)) == connectTask)
                {
                    await connectTask; // propagate any exception
                    return tcp.Connected;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Connects via WebSocket and checks for the OBS Hello message (OpCode 0).
        /// Returns a DiscoveredOBS if it's a valid OBS WebSocket, null otherwise.
        /// </summary>
        private static async Task<DiscoveredOBS?> VerifyObsWebSocketAsync(string url)
        {
            try
            {
                using var ws = new ClientWebSocket();
                ws.Options.SetRequestHeader("Sec-WebSocket-Protocol", "obswebsocket.json");
                ws.Options.AddSubProtocol("obswebsocket.json");

                using var cts = new CancellationTokenSource(WsVerifyTimeout);
                await ws.ConnectAsync(new Uri(url), cts.Token);

                // Read the Hello message
                var buffer = new byte[4096];
                var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), cts.Token);
                if (result.MessageType != WebSocketMessageType.Text)
                    return null;

                var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                var msg = JsonConvert.DeserializeObject<HelloProbe>(json);

                if (msg?.Op != 0) // OpCode 0 = Hello
                    return null;

                // Close gracefully
                try
                {
                    await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "probe", CancellationToken.None);
                }
                catch { }

                return new DiscoveredOBS
                {
                    Url = url,
                    RequiresAuth = msg.Data?.Authentication != null,
                    RpcVersion = msg.Data?.RpcVersion
                };
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Builds a list of (ip, port) targets for the local /24 subnet.
        /// Skips the host's own address and loopback.
        /// </summary>
        private static List<(string ip, int port)> GetLocalSubnetTargets(int port)
        {
            var targets = new List<(string, int)>();
            try
            {
                foreach (var iface in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (iface.OperationalStatus != OperationalStatus.Up) continue;
                    if (iface.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                    foreach (var addr in iface.GetIPProperties().UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily != AddressFamily.InterNetwork) continue;

                        var ip = addr.Address.GetAddressBytes();
                        var mask = addr.IPv4Mask.GetAddressBytes();

                        // Only scan /24 or smaller subnets to keep it fast
                        if (mask[0] != 255 || mask[1] != 255 || mask[2] != 255) continue;

                        for (int i = 1; i < 255; i++)
                        {
                            var candidate = new byte[] { ip[0], ip[1], ip[2], (byte)i };
                            // Skip the host's own address
                            if (candidate.SequenceEqual(ip)) continue;
                            targets.Add((new IPAddress(candidate).ToString(), port));
                        }
                    }
                }
            }
            catch { }
            return targets;
        }

        private static HashSet<string> GetConfiguredUrls(IEnumerable<OBSConnection>? configuredConnections)
        {
            var urls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var connection in configuredConnections ?? [])
            {
                if (!string.IsNullOrWhiteSpace(connection.Url))
                    urls.Add(NormalizeUrl(connection.Url));
            }
            return urls;
        }

        private static HashSet<string> GetConnectedUrls()
        {
            var urls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (var conn in OBSInterface.ActiveOBSConnections)
                {
                    if (!string.IsNullOrWhiteSpace(conn.ServerUrl))
                        urls.Add(NormalizeUrl(conn.ServerUrl));
                }
            }
            catch { }
            return urls;
        }

        private static string NormalizeUrl(string url)
            => url.Trim().TrimEnd('/').ToLowerInvariant();

        /// <summary>Minimal model for probing the OBS Hello JSON message.</summary>
        private class HelloProbe
        {
            [JsonProperty("op")]
            public int Op { get; set; }

            [JsonProperty("d")]
            public HelloData? Data { get; set; }

            public class HelloData
            {
                [JsonProperty("obsWebSocketVersion")]
                public string? ObsWebSocketVersion { get; set; }

                [JsonProperty("rpcVersion")]
                public int? RpcVersion { get; set; }

                [JsonProperty("authentication")]
                public object? Authentication { get; set; }
            }
        }
    }
}
