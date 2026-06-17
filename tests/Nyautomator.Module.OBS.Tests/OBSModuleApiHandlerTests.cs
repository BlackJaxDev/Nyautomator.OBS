using System.Text;
using System.Text.Json;
using Nyautomator.Module.Abstractions;
using Nyautomator.Modules.OBS;
using Nyautomator.OBS;
using Nyautomator.Runtime.Abstractions;
using Xunit;

namespace Nyautomator.Module.OBS.Tests;

public sealed class OBSModuleApiHandlerTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task Status_ReturnsConfiguredAndActiveConnections()
    {
        var manager = new FakeObsConnectionManager
        {
            ActiveConnections = [new ObsActiveConnection("ws://localhost:4455", false)]
        };
        manager.SetResponse("ws://localhost:4455", "GetStreamStatus", new { outputActive = false });
        manager.SetResponse("ws://localhost:4455", "GetRecordStatus", new { outputActive = false });
        var options = new OBSModuleOptions
        {
            Connections = [new OBSConnection { Url = "ws://localhost:4455", Pass = "secret", UseMsgPack = false }]
        };
        var handler = new OBSModuleApiHandler(new FakeOptionsProvider(options), manager);

        var response = await handler.HandleAsync(Request("GET", "/status"), CancellationToken.None);

        Assert.Equal(200, response.StatusCode);
        var json = ToJson(response.Body);
        Assert.True(json.GetProperty("connected").GetBoolean());
        Assert.Equal(1, json.GetProperty("activeConnections").GetInt32());
        Assert.Equal(1, json.GetProperty("configuredConnections").GetInt32());
        Assert.False(json.GetProperty("isStreaming").GetBoolean());
        Assert.False(json.GetProperty("isRecording").GetBoolean());
    }

    [Fact]
    public async Task Connect_UsesConfiguredConnections_WhenBodyDoesNotSpecifyUrl()
    {
        var manager = new FakeObsConnectionManager();
        var options = new OBSModuleOptions
        {
            Connections =
            [
                new OBSConnection { Url = "ws://localhost:4455", Pass = "one" },
                new OBSConnection { Url = "ws://localhost:4456", Pass = "two", UseMsgPack = true }
            ]
        };
        var handler = new OBSModuleApiHandler(new FakeOptionsProvider(options), manager);

        var response = await handler.HandleAsync(Request("POST", "/connect", "{}"), CancellationToken.None);

        Assert.Equal(200, response.StatusCode);
        Assert.Equal(new[] { "ws://localhost:4455", "ws://localhost:4456" }, manager.ConnectAttempts.Select(static item => item.Url));
        Assert.Equal("two", manager.ConnectAttempts[1].Pass);
        Assert.True(manager.ConnectAttempts[1].UseMsgPack);
    }

    [Fact]
    public async Task LiveState_UsesStreamAndRecordStatus()
    {
        var manager = new FakeObsConnectionManager
        {
            ActiveConnections = [new ObsActiveConnection("ws://localhost:4455", false)]
        };
        manager.SetResponse("ws://localhost:4455", "GetStreamStatus", new { outputActive = true });
        manager.SetResponse("ws://localhost:4455", "GetRecordStatus", new { outputState = "OBS_WEBSOCKET_OUTPUT_STARTED" });
        var handler = new OBSModuleApiHandler(new FakeOptionsProvider(new OBSModuleOptions()), manager);

        var response = await handler.HandleAsync(Request("GET", "/live-state"), CancellationToken.None);

        Assert.Equal(200, response.StatusCode);
        var json = ToJson(response.Body);
        Assert.True(json.GetProperty("isLive").GetBoolean());
        Assert.True(json.GetProperty("isStreaming").GetBoolean());
        Assert.True(json.GetProperty("isRecording").GetBoolean());
        Assert.Contains("streaming and recording", json.GetProperty("summary").GetString(), StringComparison.OrdinalIgnoreCase);
    }

    private static ModuleApiRequest Request(string method, string path, string? body = null)
    {
        var bytes = Encoding.UTF8.GetBytes(body ?? string.Empty);
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (body is not null)
            headers["Content-Length"] = bytes.Length.ToString();

        return new ModuleApiRequest(
            "obs",
            method,
            path,
            new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase),
            new MemoryStream(bytes),
            body is null ? null : "application/json",
            headers);
    }

    private static JsonElement ToJson(object? body)
        => JsonSerializer.SerializeToElement(body, JsonOptions);

    private sealed class FakeOptionsProvider(OBSModuleOptions options) : IModuleOptionsProvider
    {
        public event Action<ModuleOptionsChangedEventArgs>? ModuleOptionsChanged;

        public T Get<T>(string moduleId) where T : new()
            => Get(moduleId, new T());

        public T Get<T>(string moduleId, T defaults)
            => options is T typed ? typed : defaults;

        public bool TryGetRaw(string moduleId, out JsonElement raw)
        {
            raw = JsonSerializer.SerializeToElement(options, JsonOptions);
            return true;
        }

        public bool Write<T>(string moduleId, T options, bool force = true)
        {
            ModuleOptionsChanged?.Invoke(new ModuleOptionsChangedEventArgs(moduleId, JsonSerializer.SerializeToElement(options, JsonOptions)));
            return true;
        }
    }

    private sealed class FakeObsConnectionManager : IObsConnectionManager
    {
        private readonly Dictionary<(string Url, string RequestType), OBSInterface.RequestResponseMessage> _responses = new();

        public IReadOnlyList<ObsActiveConnection> ActiveConnections { get; set; } = [];

        public List<OBSConnection> ConnectAttempts { get; } = [];

        public Task<bool> ConnectAsync(OBSConnection connection, CancellationToken cancellationToken)
        {
            ConnectAttempts.Add(connection);
            ActiveConnections = ConnectAttempts
                .Where(static item => !string.IsNullOrWhiteSpace(item.Url))
                .Select(static item => new ObsActiveConnection(item.Url, item.UseMsgPack == true))
                .ToArray();
            return Task.FromResult(true);
        }

        public Task<bool> DisconnectAsync(string url, CancellationToken cancellationToken)
            => Task.FromResult(true);

        public Task<IReadOnlyList<OBSDiscovery.DiscoveredOBS>> DiscoverAsync(
            bool scanSubnet,
            int[]? extraPorts,
            IEnumerable<OBSConnection> configuredConnections,
            CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<OBSDiscovery.DiscoveredOBS>>([]);

        public Task<OBSInterface.RequestResponseMessage?> SendRequestAsync(
            string? url,
            string requestType,
            object? requestData,
            int timeoutMs,
            CancellationToken cancellationToken)
        {
            var key = (NormalizeUrl(url), requestType);
            return Task.FromResult(_responses.TryGetValue(key, out var response) ? response : null);
        }

        public Task<OBSInterface.RequestBatchResponseMessage?> SendBatchAsync(
            string? url,
            OBSInterface.RequestBatchExecutionType executionType,
            IEnumerable<object> requests,
            bool haltOnFailure,
            int timeoutMs,
            CancellationToken cancellationToken)
            => Task.FromResult<OBSInterface.RequestBatchResponseMessage?>(new OBSInterface.RequestBatchResponseMessage());

        public void SetResponse(string url, string requestType, object responseData)
        {
            _responses[(NormalizeUrl(url), requestType)] = new OBSInterface.RequestResponseMessage
            {
                RequestType = requestType,
                RequestStatus = new OBSInterface.RequestStatus { Result = true },
                ResponseData = responseData
            };
        }

        private static string NormalizeUrl(string? url)
            => (url ?? string.Empty).Trim().TrimEnd('/').ToLowerInvariant();
    }
}
