using System;
using System.Threading.Tasks;

namespace NyautomatorUI.Server.Automation;

[AutomationOutputs(
    "out",
    "uuid",
    "scene",
    "name",
    "statusmessage",
    "connected",
    "success",
    "hasvalue",
    "timedout",
    "statuscode",
    "timestamp",
    "raw"
)]
public sealed class ObsActiveSceneNode : ValueNodeType
{
    public override string Id => "Value.OBS.ActiveScene";
    public override string DisplayName => "OBS: Active Scene";
    public override string Description => "Reports the active OBS program scene, including status metadata and the raw response payload.";

    [OptionsProvider(typeof(ObsUrlOptionsProvider))]
    public string? ObsUrl { get; set; }

    public double CacheDurationMilliseconds { get; set; } = 250d;
    public double RequestTimeoutMilliseconds { get; set; } = 2000d;

    private readonly object _sync = new();
    private ActiveSceneSnapshot _lastSnapshot;
    private bool _hasSnapshot;

    public override object? ComputeValue(string? outputHandle)
    {
        var handle = ObsValueNodeHelper.NormalizeHandle(outputHandle);
        var snapshot = Evaluate();

        return handle switch
        {
            "uuid" => snapshot.SceneUuid,
            "scene" or "name" or "out" or "" => snapshot.SceneName,
            "connected" => snapshot.HasConnection,
            "success" => snapshot.RequestSucceeded,
            "hasvalue" => snapshot.HasScene,
            "timedout" => snapshot.TimedOut,
            "statuscode" => snapshot.StatusCode,
            "statusmessage" => snapshot.StatusMessage,
            "timestamp" => snapshot.Timestamp,
            "raw" => snapshot.RawData,
            _ => snapshot.SceneName
        };
    }

    public override Type? GetOutputType(string? outputHandle)
    {
        var handle = ObsValueNodeHelper.NormalizeHandle(outputHandle);
        return ResolveOutputTypeToken(handle switch
        {
            "uuid" or "scene" or "name" or "statusmessage" => "string",
            "connected" or "success" or "hasvalue" or "timedout" => "boolean",
            "statuscode" => "int32",
            "timestamp" => "object:System.DateTimeOffset",
            "raw" => null,
            _ => "string"
        }, fallbackToObject: false);
    }

    private ActiveSceneSnapshot Evaluate()
    {
        lock (_sync)
        {
            var now = DateTimeOffset.UtcNow;
            var cacheWindow = TimeSpan.FromMilliseconds(Math.Max(0d, double.IsFinite(CacheDurationMilliseconds) ? CacheDurationMilliseconds : 0d));
            if (_hasSnapshot && cacheWindow > TimeSpan.Zero && now - _lastSnapshot.Timestamp <= cacheWindow)
                return _lastSnapshot;

            var connection = ObsValueNodeHelper.ResolveConnection(ObsUrl);
            if (connection is null)
            {
                var disconnected = new ActiveSceneSnapshot(false, false, false, null, null, null, "No OBS connection available.", null, now);
                _lastSnapshot = disconnected;
                _hasSnapshot = true;
                return disconnected;
            }

            var timeout = NormalizeTimeout(RequestTimeoutMilliseconds);

            try
            {
                var responseTask = connection.SendRequestAsync("GetCurrentProgramScene", null, timeout);
                var response = responseTask?.GetAwaiter().GetResult();

                if (response?.RequestStatus?.Result == true)
                {
                    var data = response.ResponseData;
                    var name = ObsValueNodeHelper.GetStringField(data, "currentProgramSceneName")
                               ?? ObsValueNodeHelper.GetStringField(data, "sceneName");
                    if (!string.IsNullOrWhiteSpace(name))
                        name = name!.Trim();
                    var uuid = ObsValueNodeHelper.GetStringField(data, "currentProgramSceneUuid")
                               ?? ObsValueNodeHelper.GetStringField(data, "sceneUuid");

                    var snapshot = new ActiveSceneSnapshot(
                        HasConnection: true,
                        RequestSucceeded: true,
                        TimedOut: false,
                        SceneName: string.IsNullOrWhiteSpace(name) ? null : name,
                        SceneUuid: string.IsNullOrWhiteSpace(uuid) ? null : uuid,
                        StatusCode: response.RequestStatus?.Code,
                        StatusMessage: response.RequestStatus?.Comment,
                        RawData: ObsValueNodeHelper.ClonePayload(data),
                        Timestamp: DateTimeOffset.UtcNow);

                    _lastSnapshot = snapshot;
                    _hasSnapshot = true;
                    return snapshot;
                }

                var failure = new ActiveSceneSnapshot(
                    HasConnection: true,
                    RequestSucceeded: false,
                    TimedOut: false,
                    SceneName: null,
                    SceneUuid: null,
                    StatusCode: response?.RequestStatus?.Code,
                    StatusMessage: response?.RequestStatus?.Comment ?? "OBS request failed.",
                    RawData: ObsValueNodeHelper.ClonePayload(response?.ResponseData),
                    Timestamp: DateTimeOffset.UtcNow);

                _lastSnapshot = failure;
                _hasSnapshot = true;
                return failure;
            }
            catch (TaskCanceledException)
            {
                var timeoutSnapshot = new ActiveSceneSnapshot(
                    HasConnection: true,
                    RequestSucceeded: false,
                    TimedOut: true,
                    SceneName: null,
                    SceneUuid: null,
                    StatusCode: null,
                    StatusMessage: "OBS request timed out.",
                    RawData: null,
                    Timestamp: DateTimeOffset.UtcNow);

                _lastSnapshot = timeoutSnapshot;
                _hasSnapshot = true;
                return timeoutSnapshot;
            }
            catch (Exception ex)
            {
                var errorSnapshot = new ActiveSceneSnapshot(
                    HasConnection: true,
                    RequestSucceeded: false,
                    TimedOut: false,
                    SceneName: null,
                    SceneUuid: null,
                    StatusCode: null,
                    StatusMessage: ex.Message,
                    RawData: null,
                    Timestamp: DateTimeOffset.UtcNow);

                _lastSnapshot = errorSnapshot;
                _hasSnapshot = true;
                return errorSnapshot;
            }
        }
    }

    private static int NormalizeTimeout(double value)
    {
        if (!double.IsFinite(value))
            return 2000;

        var rounded = (int)Math.Round(value);
        if (rounded < 100)
            rounded = 100;
        if (rounded > 15000)
            rounded = 15000;
        return rounded;
    }

    private readonly record struct ActiveSceneSnapshot(
        bool HasConnection,
        bool RequestSucceeded,
        bool TimedOut,
        string? SceneName,
        string? SceneUuid,
        int? StatusCode,
        string? StatusMessage,
        object? RawData,
        DateTimeOffset Timestamp)
    {
        public bool HasScene => !string.IsNullOrWhiteSpace(SceneName);
    }
}
