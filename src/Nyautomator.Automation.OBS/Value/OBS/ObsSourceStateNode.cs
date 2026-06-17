using System;
using System.Threading.Tasks;

namespace NyautomatorUI.Server.Automation;

[AutomationOutputs(
    "out",
    "visible",
    "muted",
    "hasvisibility",
    "hasmute",
    "connected",
    "visibilitytimedout",
    "mutetimedout",
    "sceneitemid",
    "visibilitystatuscode",
    "mutestatuscode",
    "visibilitystatusmessage",
    "mutestatusmessage",
    "timestamp",
    "visibilityraw",
    "muteraw"
)]
public sealed class ObsSourceStateNode : ValueNodeType
{
    public override string Id => "Value.OBS.SourceState";
    public override string DisplayName => "OBS: Source State";
    public override string Description => "Retrieves visibility and mute state for an OBS source, exposing detailed status metadata.";

    [OptionsProvider(typeof(ObsUrlOptionsProvider))]
    public string? ObsUrl { get; set; }

    public string SceneName { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public bool CheckVisibility { get; set; } = true;
    public bool CheckMute { get; set; } = true;
    public double CacheDurationMilliseconds { get; set; } = 250d;
    public double RequestTimeoutMilliseconds { get; set; } = 2000d;

    private readonly object _sync = new();
    private SourceStateSnapshot _lastSnapshot;
    private bool _hasSnapshot;

    public override object? ComputeValue(string? outputHandle)
    {
        var handle = ObsValueNodeHelper.NormalizeHandle(outputHandle);
        var snapshot = Evaluate();

        return handle switch
        {
            "visible" or "out" or "" => snapshot.Visible,
            "muted" => snapshot.Muted,
            "hasvisibility" => snapshot.HasVisibility,
            "hasmute" => snapshot.HasMute,
            "connected" => snapshot.HasConnection,
            "sceneitemid" => snapshot.SceneItemId,
            "visibilitystatuscode" => snapshot.VisibilityStatusCode,
            "visibilitystatusmessage" => snapshot.VisibilityStatusMessage,
            "visibilitytimedout" => snapshot.VisibilityTimedOut,
            "visibilityraw" => snapshot.VisibilityPayload,
            "mutestatuscode" => snapshot.MuteStatusCode,
            "mutestatusmessage" => snapshot.MuteStatusMessage,
            "mutetimedout" => snapshot.MuteTimedOut,
            "muteraw" => snapshot.MutePayload,
            "timestamp" => snapshot.Timestamp,
            _ => snapshot.Visible ?? (snapshot.Muted.HasValue ? !snapshot.Muted.Value : null)
        };
    }

    public override Type? GetOutputType(string? outputHandle)
    {
        var handle = ObsValueNodeHelper.NormalizeHandle(outputHandle);
        return ResolveOutputTypeToken(handle switch
        {
            "visible" or "muted" or "hasvisibility" or "hasmute" or "connected" or "visibilitytimedout" or "mutetimedout" => "boolean",
            "sceneitemid" => "int32",
            "visibilitystatuscode" or "mutestatuscode" => "int32",
            "visibilitystatusmessage" or "mutestatusmessage" => "string",
            "timestamp" => "object:System.DateTimeOffset",
            "visibilityraw" or "muteraw" => null,
            _ => null
        }, fallbackToObject: false);
    }

    private SourceStateSnapshot Evaluate()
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
                var disconnected = SourceStateSnapshot.Disconnected(now);
                _lastSnapshot = disconnected;
                _hasSnapshot = true;
                return disconnected;
            }

            var timeout = NormalizeTimeout(RequestTimeoutMilliseconds);
            var sceneName = SceneName?.Trim() ?? string.Empty;
            var sourceName = SourceName?.Trim() ?? string.Empty;

            bool? visible = null;
            bool? muted = null;
            int? sceneItemId = null;

            bool visibilityTimedOut = false;
            int? visibilityStatusCode = null;
            string? visibilityStatusMessage = null;
            object? visibilityPayload = null;
            bool attemptedVisibility = CheckVisibility && !string.IsNullOrWhiteSpace(sceneName) && !string.IsNullOrWhiteSpace(sourceName);

            if (attemptedVisibility)
            {
                try
                {
                    var idResponse = connection.SendRequestAsync("GetSceneItemId", new { sceneName, sourceName, searchOffset = 0 }, timeout)?.GetAwaiter().GetResult();
                    if (idResponse?.RequestStatus?.Result == true)
                    {
                        sceneItemId = ObsValueNodeHelper.GetIntField(idResponse.ResponseData, "sceneItemId");
                        if (sceneItemId.HasValue)
                        {
                            var enabledResponse = connection.SendRequestAsync("GetSceneItemEnabled", new { sceneName, sceneItemId = sceneItemId.Value }, timeout)?.GetAwaiter().GetResult();
                            visibilityStatusCode = enabledResponse?.RequestStatus?.Code;
                            visibilityStatusMessage = enabledResponse?.RequestStatus?.Comment;
                            if (enabledResponse?.RequestStatus?.Result == true)
                            {
                                visible = ObsValueNodeHelper.GetBoolField(enabledResponse.ResponseData, "sceneItemEnabled");
                                visibilityPayload = ObsValueNodeHelper.ClonePayload(enabledResponse?.ResponseData);
                            }
                        }
                        else
                        {
                            visibilityStatusMessage = "Scene item not found.";
                        }
                    }
                    else
                    {
                        visibilityStatusCode = idResponse?.RequestStatus?.Code;
                        visibilityStatusMessage = idResponse?.RequestStatus?.Comment ?? "Failed to locate scene item.";
                    }
                }
                catch (TaskCanceledException)
                {
                    visibilityTimedOut = true;
                    visibilityStatusMessage = "OBS request timed out.";
                }
                catch (Exception ex)
                {
                    visibilityStatusMessage = ex.Message;
                }
            }

            bool muteTimedOut = false;
            int? muteStatusCode = null;
            string? muteStatusMessage = null;
            object? mutePayload = null;
            bool attemptedMute = CheckMute && !string.IsNullOrWhiteSpace(sourceName);

            if (attemptedMute)
            {
                try
                {
                    var muteResponse = connection.SendRequestAsync("GetInputMute", new { inputName = sourceName }, timeout)?.GetAwaiter().GetResult();
                    muteStatusCode = muteResponse?.RequestStatus?.Code;
                    muteStatusMessage = muteResponse?.RequestStatus?.Comment;
                    if (muteResponse?.RequestStatus?.Result == true)
                    {
                        muted = ObsValueNodeHelper.GetBoolField(muteResponse.ResponseData, "inputMuted");
                        mutePayload = ObsValueNodeHelper.ClonePayload(muteResponse?.ResponseData);
                    }
                }
                catch (TaskCanceledException)
                {
                    muteTimedOut = true;
                    muteStatusMessage = "OBS request timed out.";
                }
                catch (Exception ex)
                {
                    muteStatusMessage = ex.Message;
                }
            }

            var snapshot = new SourceStateSnapshot(
                HasConnection: true,
                Visible: visible,
                Muted: muted,
                SceneItemId: sceneItemId,
                HasVisibility: attemptedVisibility && visible.HasValue,
                HasMute: attemptedMute && muted.HasValue,
                VisibilityStatusCode: visibilityStatusCode,
                VisibilityStatusMessage: visibilityStatusMessage,
                VisibilityTimedOut: visibilityTimedOut,
                VisibilityPayload: visibilityPayload,
                MuteStatusCode: muteStatusCode,
                MuteStatusMessage: muteStatusMessage,
                MuteTimedOut: muteTimedOut,
                MutePayload: mutePayload,
                Timestamp: DateTimeOffset.UtcNow);

            _lastSnapshot = snapshot;
            _hasSnapshot = true;
            return snapshot;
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

    private readonly record struct SourceStateSnapshot(
        bool HasConnection,
        bool? Visible,
        bool? Muted,
        int? SceneItemId,
        bool HasVisibility,
        bool HasMute,
        int? VisibilityStatusCode,
        string? VisibilityStatusMessage,
        bool VisibilityTimedOut,
        object? VisibilityPayload,
        int? MuteStatusCode,
        string? MuteStatusMessage,
        bool MuteTimedOut,
        object? MutePayload,
        DateTimeOffset Timestamp)
    {
        public static SourceStateSnapshot Disconnected(DateTimeOffset timestamp)
            => new(false, null, null, null, false, false, null, "No OBS connection available.", false, null, null, "No OBS connection available.", false, null, timestamp);
    }
}
