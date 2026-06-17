using System;
using System.Threading.Tasks;

namespace NyautomatorUI.Server.Automation;

[AutomationOutputs(
    "out",
    "profile",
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
public sealed class ObsCurrentProfileNode : ValueNodeType
{
    public override string Id => "Value.OBS.CurrentProfile";
    public override string DisplayName => "OBS: Current Profile";
    public override string Description => "Reports the current OBS profile name so flows can switch automation settings by OBS profile.";

    [OptionsProvider(typeof(ObsUrlOptionsProvider))]
    public string? ObsUrl { get; set; }

    public double CacheDurationMilliseconds { get; set; } = 250d;
    public double RequestTimeoutMilliseconds { get; set; } = 2000d;

    private readonly object _sync = new();
    private CurrentProfileSnapshot _lastSnapshot;
    private bool _hasSnapshot;

    public override object? ComputeValue(string? outputHandle)
    {
        var handle = ObsValueNodeHelper.NormalizeHandle(outputHandle);
        var snapshot = Evaluate();

        return handle switch
        {
            "profile" or "name" or "out" or "" => snapshot.ProfileName,
            "connected" => snapshot.HasConnection,
            "success" => snapshot.RequestSucceeded,
            "hasvalue" => snapshot.HasProfile,
            "timedout" => snapshot.TimedOut,
            "statuscode" => snapshot.StatusCode,
            "statusmessage" => snapshot.StatusMessage,
            "timestamp" => snapshot.Timestamp,
            "raw" => snapshot.RawData,
            _ => snapshot.ProfileName
        };
    }

    public override Type? GetOutputType(string? outputHandle)
    {
        var handle = ObsValueNodeHelper.NormalizeHandle(outputHandle);
        return ResolveOutputTypeToken(handle switch
        {
            "profile" or "name" or "statusmessage" => "string",
            "connected" or "success" or "hasvalue" or "timedout" => "boolean",
            "statuscode" => "int32",
            "timestamp" => "object:System.DateTimeOffset",
            "raw" => null,
            _ => "string"
        }, fallbackToObject: false);
    }

    private CurrentProfileSnapshot Evaluate()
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
                var disconnected = new CurrentProfileSnapshot(false, false, false, null, null, "No OBS connection available.", null, now);
                _lastSnapshot = disconnected;
                _hasSnapshot = true;
                return disconnected;
            }

            var timeout = NormalizeTimeout(RequestTimeoutMilliseconds);

            try
            {
                var responseTask = connection.SendRequestAsync("GetProfileList", null, timeout);
                var response = responseTask?.GetAwaiter().GetResult();

                if (response?.RequestStatus?.Result == true)
                {
                    var data = response.ResponseData;
                    var name = ObsValueNodeHelper.GetStringField(data, "currentProfileName")
                               ?? ObsValueNodeHelper.GetStringField(data, "currentProfile")
                               ?? ObsValueNodeHelper.GetStringField(data, "profileName");
                    if (!string.IsNullOrWhiteSpace(name))
                        name = name!.Trim();

                    var snapshot = new CurrentProfileSnapshot(
                        HasConnection: true,
                        RequestSucceeded: true,
                        TimedOut: false,
                        ProfileName: string.IsNullOrWhiteSpace(name) ? null : name,
                        StatusCode: response.RequestStatus?.Code,
                        StatusMessage: response.RequestStatus?.Comment,
                        RawData: ObsValueNodeHelper.ClonePayload(data),
                        Timestamp: DateTimeOffset.UtcNow);

                    _lastSnapshot = snapshot;
                    _hasSnapshot = true;
                    return snapshot;
                }

                var failure = new CurrentProfileSnapshot(
                    HasConnection: true,
                    RequestSucceeded: false,
                    TimedOut: false,
                    ProfileName: null,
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
                var timeoutSnapshot = new CurrentProfileSnapshot(
                    HasConnection: true,
                    RequestSucceeded: false,
                    TimedOut: true,
                    ProfileName: null,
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
                var errorSnapshot = new CurrentProfileSnapshot(
                    HasConnection: true,
                    RequestSucceeded: false,
                    TimedOut: false,
                    ProfileName: null,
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

    private readonly record struct CurrentProfileSnapshot(
        bool HasConnection,
        bool RequestSucceeded,
        bool TimedOut,
        string? ProfileName,
        int? StatusCode,
        string? StatusMessage,
        object? RawData,
        DateTimeOffset Timestamp)
    {
        public bool HasProfile => !string.IsNullOrWhiteSpace(ProfileName);
    }
}