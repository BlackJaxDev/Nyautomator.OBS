using MessagePack;
using Newtonsoft.Json;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        private ClientWebSocket _client = new();
        private readonly CancellationTokenSource cts = new();

        public static List<OBSInterface> ActiveOBSConnections { get; } = [];

        // New: events to notify observers when connections are added/removed
        public static event Action<OBSInterface>? ConnectionAdded;
        public static event Action<OBSInterface>? ConnectionRemoved;

        public bool UseMsgPack { get; private set; } = false;

        // Track the server URL this interface is connected to
        public string? ServerUrl { get; private set; }

        private EventSubscription _subscriptions = EventSubscription.All;
        public EventSubscription Subscriptions
        {
            get => _subscriptions;
            set
            {
                if (_subscriptions == value)
                    return;

                _subscriptions = value;
                Task.Run(SendReidentify);
            }
        }

        public OBSEventManager EventManager { get; } = new OBSEventManager();

        // Map of requestId -> completion source awaiting a single response
        private readonly Dictionary<string, TaskCompletionSource<RequestResponseMessage>> _pendingRequests = new(StringComparer.OrdinalIgnoreCase);
        // Map of batch requestId -> completion source awaiting a batch response
        private readonly Dictionary<string, TaskCompletionSource<RequestBatchResponseMessage>> _pendingBatchRequests = new(StringComparer.OrdinalIgnoreCase);
        private readonly object _pendingLock = new();

        private static string NormalizeUrl(string? url)
            => (url ?? string.Empty).Trim().TrimEnd('/').ToLowerInvariant();

        public static async Task<bool> Connect(OBSConnection connection)
        {
            if (connection.Url is null)
                return false;

            return await Connect(connection.Url, connection.Pass, connection.UseMsgPack ?? false);
        }
        public static async Task<bool> Connect(string obsWebsocketServer = "ws://127.0.0.1:4455", string? obsPassword = null, bool useMsgPack = false)
        {
            var normalized = NormalizeUrl(obsWebsocketServer);
            // Prevent multiple connections to the same OBS endpoint
            if (ActiveOBSConnections.Any(x => NormalizeUrl(x.ServerUrl) == normalized))
                return false;

            var obs = new OBSInterface();
            bool success = await obs.ConnectInternal(obsWebsocketServer, obsPassword, useMsgPack);
            if (success)
            {
                ActiveOBSConnections.Add(obs);
                try { ConnectionAdded?.Invoke(obs); } catch { }
            }
            return success;
        }
        private async Task<bool> ConnectInternal(string obsWebsocketServer = "ws://127.0.0.1:4455", string? obsPassword = null, bool useMsgPack = false)
        {
            UseMsgPack = useMsgPack;
            ServerUrl = obsWebsocketServer;

            if (useMsgPack)
            {
                _client.Options.SetRequestHeader("Sec-WebSocket-Protocol", "obswebsocket.msgpack");
                _client.Options.AddSubProtocol("obswebsocket.msgpack");
            }
            else
            {
                _client.Options.SetRequestHeader("Sec-WebSocket-Protocol", "obswebsocket.json");
                _client.Options.AddSubProtocol("obswebsocket.json");
            }

            try
            {
                await _client.ConnectAsync(new Uri(obsWebsocketServer), cts.Token);
                var (success, challenge, salt) = await HandleHello();
                if (!success)
                {
                    Console.WriteLine("[OBS ] Hello failed");
                    return false;
                }
                await SendIdentify(obsPassword, challenge, salt);
                bool identified = await HandleIdentified();
                if (identified)
                    ListenForEvents();
                return identified;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[OBS ] Failed to connect to OBS @ {obsWebsocketServer}: {ex.Message}");
                return false;
            }
        }

        public async Task Disconnect()
        {
            cts.Cancel();
            try
            {
                await _client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
            }
            catch { }
            finally
            {
                // Remove from active list
                bool removed = false;
                try { removed = ActiveOBSConnections.Remove(this); } catch { }
                if (removed)
                {
                    try { ConnectionRemoved?.Invoke(this); } catch { }
                }

                // Fail any pending requests
                lock (_pendingLock)
                {
                    foreach (var kv in _pendingRequests)
                        kv.Value.TrySetCanceled();
                    _pendingRequests.Clear();
                    foreach (var kv in _pendingBatchRequests)
                        kv.Value.TrySetCanceled();
                    _pendingBatchRequests.Clear();
                }
            }
        }

        public async void ListenForEvents()
        {
            Console.WriteLine("[OBS ] Started listening for OBS events.");
            try
            {
                while (_client.State == WebSocketState.Open)
                {
                    var message = await ReceiveMessage();
                    if (message?.Data is null)
                        continue;

                    switch (message.Op)
                    {
                        case WebSocketOpCode.Event when message.Data is EventMessage evt:
                            EventManager.HandleEvent(evt.EventType, evt.EventData);
                            break;
                        case WebSocketOpCode.RequestResponse when message.Data is RequestResponseMessage resp:
                            if (!string.IsNullOrWhiteSpace(resp.RequestId))
                            {
                                TaskCompletionSource<RequestResponseMessage>? tcs = null;
                                lock (_pendingLock)
                                    _pendingRequests.Remove(resp.RequestId, out tcs);
                                tcs?.TrySetResult(resp);
                            }
                            break;
                        case WebSocketOpCode.RequestBatchResponse when message.Data is RequestBatchResponseMessage bresp:
                            if (!string.IsNullOrWhiteSpace(bresp.RequestId))
                            {
                                TaskCompletionSource<RequestBatchResponseMessage>? tcs = null;
                                lock (_pendingLock)
                                    _pendingBatchRequests.Remove(bresp.RequestId, out tcs);
                                tcs?.TrySetResult(bresp);
                            }
                            break;
                    }
                }
            }
            catch (OperationCanceledException) { /* Normal shutdown */ }
            catch (WebSocketException) { /* Connection lost */ }
            catch (System.Net.Sockets.SocketException) { /* Socket aborted */ }
            catch (ObjectDisposedException) { /* Client disposed */ }
            catch (Exception ex)
            {
                Console.WriteLine($"[OBS ] Error in event listener: {ex.Message}");
            }
            Console.WriteLine("[OBS ] Stopped listening for OBS events.");
        }

        private async Task<(bool success, string? challenge, string? salt)> HandleHello()
        {
            (bool success, string? challenge, string? salt) auth = new(false, null, null);

            try
            {
                var msg = await ReceiveMessage();
                if (msg != null && msg.Op == WebSocketOpCode.Hello)
                {
                    Console.WriteLine("[OBS ] Received OpCode 0 Hello message");
                    auth.success = true;
                    
                    if (msg.Data is HelloMessage hello && hello.Authentication != null)
                    {
                        auth.challenge = hello.Authentication.Challenge;
                        auth.salt = hello.Authentication.Salt;
                    }

                    return auth;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("[OBS ] Failed to receive OpCode 0 Hello message");
            return auth;
        }
        private async Task SendIdentify(string? password = null, string? challenge = null, string? salt = null)
        {
            var msg = new IdentifyMessage
            {
                RpcVersion = 1,
                EventSubscriptions = _subscriptions,
            };

            if (!string.IsNullOrEmpty(password) &&
                !string.IsNullOrEmpty(challenge) &&
                !string.IsNullOrEmpty(salt))
            {
                string authString = GenerateAuthString(password, challenge, salt);
                msg.Authentication = authString;
            }

            await SendMessage(WebSocketOpCode.Identify, msg);
        }
        private async Task SendReidentify()
        {
            await SendMessage(WebSocketOpCode.Reidentify, new ReidentifyMessage { EventSubscriptions = _subscriptions });
        }
        private async Task<bool> HandleIdentified()
        {
            var message = await ReceiveMessage();
            if (message != null && message.Op == WebSocketOpCode.Identified/* && message.Data is IdentifiedMessage msg*/)
            {
                Console.WriteLine("[OBS ] Received OpCode 2 Identified message");
                return true;
            }
            Console.WriteLine("[OBS ] Failed to receive OpCode 2 Identified message");
            return false;
        }
        private static string GenerateAuthString(string password, string challenge, string salt)
        {
            // Step 1: Concatenate the password with the salt (password + salt)
            string passwordSalt = password + salt;

            // Step 2: Generate a binary SHA256 hash of the result and base64 encode it (base64_secret)
            byte[] passwordSaltHash = SHA256.HashData(Encoding.UTF8.GetBytes(passwordSalt));
            string base64Secret = Convert.ToBase64String(passwordSaltHash);

            // Step 3: Concatenate the base64_secret with the challenge sent by the server (base64_secret + challenge)
            string secretChallenge = base64Secret + challenge;

            // Step 4: Generate a binary SHA256 hash of that result and base64 encode it (authentication string)
            byte[] secretChallengeHash = SHA256.HashData(Encoding.UTF8.GetBytes(secretChallenge));
            string authenticationString = Convert.ToBase64String(secretChallengeHash);

            return authenticationString;
        }
        private async Task<WebSocketMessage?> ReceiveMessage()
        {
            WebSocketReceiveResult result;
            var buffer = new ArraySegment<byte>(new byte[8192]);

            using var ms = new MemoryStream();
            do
            {
                result = await _client.ReceiveAsync(buffer, cts.Token);
                ms.Write(buffer.Array!, buffer.Offset, result.Count);
            }
            while (!result.EndOfMessage);

            ms.Seek(0, SeekOrigin.Begin);
            try
            {
                if (result.MessageType == WebSocketMessageType.Text)
                {
                    using var reader = new StreamReader(ms, Encoding.UTF8);
                    string message = await reader.ReadToEndAsync();
                    WebSocketMessage? msg = JsonConvert.DeserializeObject<WebSocketMessage>(message);
                    return msg;
                }
                else if (result.MessageType == WebSocketMessageType.Binary)
                {
                    string message = MessagePackSerializer.Deserialize<string>(ms.ToArray());
                    WebSocketMessage? msg = JsonConvert.DeserializeObject<WebSocketMessage>(message);
                    return msg;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[OBS ] Error deserializing WebSocket message: {ex.Message}");
            }

            return null;
        }
        private async Task SendMessage(WebSocketOpCode op, IMessageData data)
        {
            WebSocketMessage msg = new()
            {
                Op = op,
                Data = data
            };

            ArraySegment<byte> buffer;

            if (UseMsgPack)
            {
                byte[] msgPackData = MessagePackSerializer.Serialize(msg);
                buffer = new ArraySegment<byte>(msgPackData);
                await _client.SendAsync(buffer, WebSocketMessageType.Binary, true, CancellationToken.None);
            }
            else
            {
                string jsonMessage = JsonConvert.SerializeObject(msg);
                buffer = new ArraySegment<byte>(Encoding.UTF8.GetBytes(jsonMessage));
                await _client.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);
            }
        }

        // ========= Request API =========
        private static string NewRequestId() => Guid.NewGuid().ToString("N");

        public async Task<RequestResponseMessage?> SendRequestAsync(string requestType, object? requestData = null, int timeoutMs = 3000)
        {
            var id = NewRequestId();
            var tcs = new TaskCompletionSource<RequestResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
            lock (_pendingLock)
                _pendingRequests[id] = tcs;

            try
            {
                await SendMessage(WebSocketOpCode.Request, new RequestMessage
                {
                    RequestId = id,
                    RequestType = requestType,
                    RequestData = requestData
                });

                using var ctsTimeout = new CancellationTokenSource(timeoutMs);
                using var _reg = ctsTimeout.Token.Register(() => tcs.TrySetCanceled());
                return await tcs.Task;
            }
            catch
            {
                lock (_pendingLock)
                    _pendingRequests.Remove(id, out _);
                return null;
            }
        }

        public async Task<RequestBatchResponseMessage?> SendBatchAsync(RequestBatchExecutionType executionType, IEnumerable<object> requests, bool haltOnFailure = true, int timeoutMs = 5000)
        {
            var id = NewRequestId();
            var tcs = new TaskCompletionSource<RequestBatchResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
            lock (_pendingLock)
                _pendingBatchRequests[id] = tcs;

            try
            {
                await SendMessage(WebSocketOpCode.RequestBatch, new RequestBatchMessage
                {
                    RequestId = id,
                    ExecutionType = executionType,
                    HaltOnFailure = haltOnFailure,
                    Requests = requests?.ToArray()
                });

                using var ctsTimeout = new CancellationTokenSource(timeoutMs);
                using var _reg = ctsTimeout.Token.Register(() => tcs.TrySetCanceled());
                return await tcs.Task;
            }
            catch
            {
                lock (_pendingLock)
                    _pendingBatchRequests.Remove(id, out _);
                return null;
            }
        }

        public Task<RequestResponseMessage?> SendRequestAsync(Requests.OBSRequestType requestType, params (string key, object? value)[] data)
            => SendRequestAsync(requestType.ToString(), data.Length == 0 ? null : data.ToDictionary(kv => kv.key, kv => kv.value));

        // Convenience wrappers for common requests used by reactions
        public Task<RequestResponseMessage?> SetCurrentProgramSceneAsync(string sceneName)
            => SendRequestAsync("SetCurrentProgramScene", new { sceneName });

        public Task<RequestResponseMessage?> GetSceneItemIdAsync(string sceneName, string sourceName)
            => SendRequestAsync("GetSceneItemId", new { sceneName, sourceName, searchOffset = 0 });

        public Task<RequestResponseMessage?> GetSceneItemEnabledAsync(string sceneName, int sceneItemId)
            => SendRequestAsync("GetSceneItemEnabled", new { sceneName, sceneItemId });

        public Task<RequestResponseMessage?> SetSceneItemEnabledAsync(string sceneName, int sceneItemId, bool sceneItemEnabled)
            => SendRequestAsync("SetSceneItemEnabled", new { sceneName, sceneItemId, sceneItemEnabled });
    }
}
