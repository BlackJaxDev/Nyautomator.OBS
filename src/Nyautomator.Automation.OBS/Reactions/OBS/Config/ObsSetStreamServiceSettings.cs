namespace NyautomatorUI.Server.Automation;

public class ObsSetStreamServiceSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.SetStreamServiceSettings";
    public override string DisplayName => "OBS: Set Stream Service Settings";
    public override string Description => "Sets current stream service settings.";
    public override string RequestName => "SetStreamServiceSettings";

    public string StreamServiceType { get; set; } = string.Empty; // e.g. rtmp_common, rtmp_custom
    public string? StreamServiceSettingsJson { get; set; } = ""; // JSON object

    protected override object? BuildRequestData() => Dict(("streamServiceType", StreamServiceType), ("streamServiceSettings", ParseJson(StreamServiceSettingsJson) ?? new System.Collections.Generic.Dictionary<string, object?>()));
}
