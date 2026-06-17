namespace NyautomatorUI.Server.Automation;

public class ObsRemoveSourceFilter : ObsRequestReactionBase
{
    public override string Id => "OBS.RemoveSourceFilter";
    public override string DisplayName => "OBS: Remove Source Filter";
    public override string Description => "Removes a filter from a source.";
    public override string RequestName => "RemoveSourceFilter";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string FilterName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("sourceName", SourceName), ("sourceUuid", SourceUuid), ("filterName", FilterName));
}
