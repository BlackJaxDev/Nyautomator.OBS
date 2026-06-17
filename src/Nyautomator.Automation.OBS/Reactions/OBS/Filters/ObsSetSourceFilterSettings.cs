namespace NyautomatorUI.Server.Automation;

public class ObsSetSourceFilterSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSourceFilterSettings";
    public override string DisplayName => "OBS: Set Source Filter Settings";
    public override string Description => "Sets the settings of a source filter.";
    public override string RequestName => "SetSourceFilterSettings";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string FilterName { get; set; } = string.Empty;
    public string FilterSettingsJson { get; set; } = "";
    public bool? Overlay { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("filterName", FilterName),
        ("filterSettings", ParseJson(FilterSettingsJson) ?? new System.Collections.Generic.Dictionary<string, object?>()),
        ("overlay", Overlay)
    );
}
