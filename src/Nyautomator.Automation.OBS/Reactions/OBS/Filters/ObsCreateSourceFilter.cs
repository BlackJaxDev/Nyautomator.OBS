namespace NyautomatorUI.Server.Automation;

public class ObsCreateSourceFilter : ObsRequestReactionBase
{
    public override string Id => "OBS.CreateSourceFilter";
    public override string DisplayName => "OBS: Create Source Filter";
    public override string Description => "Creates a new filter and adds it to the specified source.";
    public override string RequestName => "CreateSourceFilter";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string FilterName { get; set; } = string.Empty;
    public string FilterKind { get; set; } = string.Empty;
    public string? FilterSettingsJson { get; set; } = "";

    protected override object? BuildRequestData() => Dict(
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("filterName", FilterName),
        ("filterKind", FilterKind),
        ("filterSettings", ParseJson(FilterSettingsJson) ?? new System.Collections.Generic.Dictionary<string, object?>())
    );
}
