using System.Text.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Nyautomator;
using Nyautomator.Module.Abstractions;
using Nyautomator.OBS;
using Nyautomator.Runtime.Abstractions;

namespace Nyautomator.Modules.OBS;

public sealed class OBSModuleApiHandler(
    IModuleOptionsProvider? optionsProvider = null,
    IObsConnectionManager? connections = null) : IModuleApiHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IObsConnectionManager _connections = connections ?? new ObsConnectionManager();

    public string ModuleId => "obs";

    public async Task<ModuleApiResponse> HandleAsync(ModuleApiRequest request, CancellationToken cancellationToken)
    {
        var path = NormalizePath(request.Path);
        var method = request.Method.ToUpperInvariant();

        return (method, path) switch
        {
            ("GET", "/status") => await StatusAsync(cancellationToken).ConfigureAwait(false),
            ("GET", "/live-state") => await LiveStateAsync(cancellationToken).ConfigureAwait(false),
            ("GET", "/connections") => Json(ConnectionsPayload()),
            ("POST", "/connect") => await ConnectAsync(request, cancellationToken).ConfigureAwait(false),
            ("POST", "/disconnect") => await DisconnectAsync(request, cancellationToken).ConfigureAwait(false),
            ("POST", "/discover") => await DiscoverAsync(request, cancellationToken).ConfigureAwait(false),
            ("POST", "/request") => await SendRequestAsync(request, cancellationToken).ConfigureAwait(false),
            ("POST", "/batch") => await SendBatchAsync(request, cancellationToken).ConfigureAwait(false),
            _ => Json(new { ok = false, error = $"Unknown OBS module endpoint: {method} {path}" }, 404)
        };
    }

    private async Task<ModuleApiResponse> ConnectAsync(ModuleApiRequest request, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync<ConnectRequest>(request, cancellationToken).ConfigureAwait(false);
        var targets = BuildConnectTargets(body);
        var connected = 0;
        var attempted = 0;

        foreach (var target in targets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(target.Url))
                continue;

            attempted++;
            if (await _connections.ConnectAsync(target, cancellationToken).ConfigureAwait(false))
                connected++;
        }

        return Json(new
        {
            ok = true,
            success = true,
            attempted,
            connected,
            activeConnections = _connections.ActiveConnections.Count,
            connections = ActiveConnectionDtos()
        });
    }

    private async Task<ModuleApiResponse> DisconnectAsync(ModuleApiRequest request, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync<DisconnectRequest>(request, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(body.Url))
            return Json(new { ok = false, success = false, error = "OBS connection URL is required." }, 400);

        var disconnected = await _connections.DisconnectAsync(body.Url, cancellationToken).ConfigureAwait(false);
        if (!disconnected)
            return Json(new { ok = false, success = false, error = "OBS connection was not found." }, 404);

        return Json(new { ok = true, success = true, activeConnections = _connections.ActiveConnections.Count });
    }

    private async Task<ModuleApiResponse> DiscoverAsync(ModuleApiRequest request, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync<DiscoverRequest>(request, cancellationToken).ConfigureAwait(false);
        var configuredConnections = GetConfiguredConnections();
        var discovered = await _connections.DiscoverAsync(body.ScanSubnet, body.ExtraPorts, configuredConnections, cancellationToken).ConfigureAwait(false);
        var configuredUrls = configuredConnections
            .Where(connection => !string.IsNullOrWhiteSpace(connection.Url))
            .Select(connection => NormalizeUrl(connection.Url))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var endpoint in discovered)
            endpoint.AlreadyConfigured = configuredUrls.Contains(NormalizeUrl(endpoint.Url));

        return Json(new
        {
            ok = true,
            success = true,
            found = discovered.Count,
            newEndpoints = discovered.Count(endpoint => !endpoint.AlreadyConfigured && !endpoint.AlreadyConnected),
            endpoints = discovered
        });
    }

    private async Task<ModuleApiResponse> SendRequestAsync(ModuleApiRequest request, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync<RawRequest>(request, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(body.RequestType))
            return Json(new { ok = false, success = false, error = "requestType is required." }, 400);

        var response = await _connections.SendRequestAsync(
            body.Url,
            body.RequestType.Trim(),
            body.RequestData.HasValue ? ToJsonValue(body.RequestData.Value) : null,
            ClampTimeout(body.TimeoutMs, 3000),
            cancellationToken)
            .ConfigureAwait(false);

        if (response is null)
            return Json(new { ok = false, success = false, error = "No active OBS connection is available." }, 409);

        return JsonText(new
        {
            ok = response?.RequestStatus?.Result == true,
            success = response?.RequestStatus?.Result == true,
            response
        });
    }

    private async Task<ModuleApiResponse> SendBatchAsync(ModuleApiRequest request, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync<BatchRequest>(request, cancellationToken).ConfigureAwait(false);
        if (body.Requests is null || body.Requests.Count == 0)
            return Json(new { ok = false, success = false, error = "requests are required." }, 400);

        var executionType = Enum.TryParse<OBSInterface.RequestBatchExecutionType>(
            body.ExecutionType,
            ignoreCase: true,
            out var parsed)
            ? parsed
            : OBSInterface.RequestBatchExecutionType.SerialRealtime;

        var response = await _connections.SendBatchAsync(
            body.Url,
            executionType,
            body.Requests.Select(ToJsonValue).Where(value => value is not null)!,
            body.HaltOnFailure ?? true,
            ClampTimeout(body.TimeoutMs, 5000),
            cancellationToken)
            .ConfigureAwait(false);

        if (response is null)
            return Json(new { ok = false, success = false, error = "No active OBS connection is available." }, 409);

        return JsonText(new
        {
            ok = response is not null,
            success = response is not null,
            response
        });
    }

    private IEnumerable<OBSConnection> BuildConnectTargets(ConnectRequest body)
    {
        if (!string.IsNullOrWhiteSpace(body.Url))
        {
            yield return new OBSConnection
            {
                Url = body.Url,
                Pass = body.Pass,
                UseMsgPack = body.UseMsgPack
            };
            yield break;
        }

        foreach (var connection in GetConfiguredConnections())
            yield return connection;
    }

    private IReadOnlyList<OBSConnection> GetConfiguredConnections()
    {
        var moduleOptions = optionsProvider?.Get(ModuleId, OBSModuleOptions.CreateDefault())
            ?? OBSModuleOptions.CreateDefault();

        if (moduleOptions.Connections.Count > 0)
            return moduleOptions.Connections;

        return [];
    }

    private async Task<ModuleApiResponse> StatusAsync(CancellationToken cancellationToken)
    {
        var liveState = await BuildLiveStateAsync(cancellationToken).ConfigureAwait(false);
        return Json(new
        {
            ok = true,
            success = true,
            connected = _connections.ActiveConnections.Count > 0,
            activeConnections = _connections.ActiveConnections.Count,
            configuredConnections = GetConfiguredConnections().Count,
            liveState.IsLive,
            liveState.IsStreaming,
            liveState.IsRecording,
            liveState.Summary,
            connections = ActiveConnectionDtos()
        });
    }

    private async Task<ModuleApiResponse> LiveStateAsync(CancellationToken cancellationToken)
        => Json(await BuildLiveStateAsync(cancellationToken).ConfigureAwait(false));

    private async Task<ObsLiveStatePayload> BuildLiveStateAsync(CancellationToken cancellationToken)
    {
        var sources = _connections.ActiveConnections
            .Select(connection => string.IsNullOrWhiteSpace(connection.Url) ? "obs" : $"obs:{connection.Url}")
            .ToArray();

        var isStreaming = false;
        var isRecording = false;
        var warnings = new List<string>();

        foreach (var connection in _connections.ActiveConnections)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var streamStatus = await _connections.SendRequestAsync(
                connection.Url,
                "GetStreamStatus",
                null,
                1500,
                cancellationToken).ConfigureAwait(false);
            isStreaming |= ReadOutputActive(streamStatus?.ResponseData);
            if (streamStatus?.RequestStatus?.Result == false && !string.IsNullOrWhiteSpace(streamStatus.RequestStatus.Comment))
                warnings.Add(streamStatus.RequestStatus.Comment);

            var recordStatus = await _connections.SendRequestAsync(
                connection.Url,
                "GetRecordStatus",
                null,
                1500,
                cancellationToken).ConfigureAwait(false);
            isRecording |= ReadOutputActive(recordStatus?.ResponseData);
            if (recordStatus?.RequestStatus?.Result == false && !string.IsNullOrWhiteSpace(recordStatus.RequestStatus.Comment))
                warnings.Add(recordStatus.RequestStatus.Comment);
        }

        var isLive = isStreaming || isRecording;
        var summary = isStreaming && isRecording
            ? "OBS is streaming and recording."
            : isStreaming
                ? "OBS is streaming."
                : isRecording
                    ? "OBS is recording."
                    : _connections.ActiveConnections.Count > 0
                        ? "OBS is connected but not streaming or recording."
                        : "OBS is not connected.";

        return new ObsLiveStatePayload(
            true,
            true,
            isLive,
            isStreaming,
            isRecording,
            sources,
            summary,
            warnings.Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
    }

    private object ConnectionsPayload() => new
    {
        ok = true,
        success = true,
        connections = ActiveConnectionDtos(),
        configuredConnections = GetConfiguredConnections().Select(connection => new
        {
            url = connection.Url,
            useMsgPack = connection.UseMsgPack == true,
            hasPassword = !string.IsNullOrWhiteSpace(connection.Pass)
        }).ToArray()
    };

    private object[] ActiveConnectionDtos()
        => _connections.ActiveConnections
            .Select(connection => new
            {
                url = connection.Url,
                useMsgPack = connection.UseMsgPack
            })
            .ToArray();

    private static async Task<T> ReadBodyAsync<T>(ModuleApiRequest request, CancellationToken cancellationToken)
        where T : new()
    {
        if (request.Headers.TryGetValue("Content-Length", out var contentLength)
            && long.TryParse(contentLength, out var length)
            && length == 0)
        {
            return new T();
        }

        try
        {
            return await System.Text.Json.JsonSerializer.DeserializeAsync<T>(request.Body, JsonOptions, cancellationToken)
                .ConfigureAwait(false)
                ?? new T();
        }
        catch (System.Text.Json.JsonException)
        {
            return new T();
        }
    }

    private static ModuleApiResponse Json(object body, int statusCode = 200)
        => ModuleApiResponse.Json(body, statusCode);

    private static ModuleApiResponse JsonText(object body, int statusCode = 200)
        => new(statusCode, JsonConvert.SerializeObject(body), "application/json");

    private static string NormalizePath(string? path)
    {
        var normalized = "/" + (path ?? string.Empty).Trim().TrimStart('/');
        return normalized.TrimEnd('/').ToLowerInvariant() switch
        {
            "" => "/",
            var value => value
        };
    }

    private static string NormalizeUrl(string? url)
        => (url ?? string.Empty).Trim().TrimEnd('/').ToLowerInvariant();

    private static int ClampTimeout(int? timeoutMs, int fallback)
        => Math.Clamp(timeoutMs ?? fallback, 250, 30000);

    private static bool ReadOutputActive(object? data)
    {
        if (data is null)
            return false;

        try
        {
            var token = data as JToken ?? JToken.FromObject(data);
            return ReadBool(token, "outputActive")
                   ?? ReadBool(token, "streaming")
                   ?? ReadBool(token, "recording")
                   ?? ReadOutputState(token)
                   ?? false;
        }
        catch
        {
            return false;
        }
    }

    private static bool? ReadBool(JToken token, string propertyName)
    {
        if (token.Type != JTokenType.Object)
            return null;

        var property = ((JObject)token).Property(propertyName, StringComparison.OrdinalIgnoreCase);
        return property?.Value.Type == JTokenType.Boolean ? property.Value.Value<bool>() : null;
    }

    private static bool? ReadOutputState(JToken token)
    {
        if (token.Type != JTokenType.Object)
            return null;

        var property = ((JObject)token).Property("outputState", StringComparison.OrdinalIgnoreCase);
        var value = property?.Value.Type == JTokenType.String ? property.Value.Value<string>() : null;
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return value.Contains("started", StringComparison.OrdinalIgnoreCase)
               || value.Contains("starting", StringComparison.OrdinalIgnoreCase);
    }

    private static object? ToJsonValue(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Object => element.EnumerateObject()
                .ToDictionary(property => property.Name, property => ToJsonValue(property.Value), StringComparer.Ordinal),
            JsonValueKind.Array => element.EnumerateArray().Select(ToJsonValue).ToArray(),
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number when element.TryGetInt64(out var integer) => integer,
            JsonValueKind.Number when element.TryGetDouble(out var floating) => floating,
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            JsonValueKind.Undefined => null,
            _ => element.GetRawText()
        };
    }

    private sealed class ConnectRequest
    {
        public string? Url { get; set; }
        public string? Pass { get; set; }
        public bool? UseMsgPack { get; set; }
    }

    private sealed class DisconnectRequest
    {
        public string? Url { get; set; }
    }

    private sealed class DiscoverRequest
    {
        public bool ScanSubnet { get; set; }
        public int[]? ExtraPorts { get; set; }
    }

    private sealed class RawRequest
    {
        public string? Url { get; set; }
        public string? RequestType { get; set; }
        public JsonElement? RequestData { get; set; }
        public int? TimeoutMs { get; set; }
    }

    private sealed class BatchRequest
    {
        public string? Url { get; set; }
        public string? ExecutionType { get; set; }
        public List<JsonElement>? Requests { get; set; }
        public bool? HaltOnFailure { get; set; }
        public int? TimeoutMs { get; set; }
    }

    private sealed record ObsLiveStatePayload(
        bool Ok,
        bool Success,
        bool IsLive,
        bool IsStreaming,
        bool IsRecording,
        IReadOnlyList<string> Sources,
        string Summary,
        IReadOnlyList<string> Warnings);
}
