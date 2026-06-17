namespace NyautomatorUI.Server.Automation;

public class ObsGetSourceFilter : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSourceFilter";
    public override string DisplayName => "OBS: Get Source Filter";
    public override string Description => "Gets the info for a specific source filter.";
    public override string RequestName => "GetSourceFilter";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string FilterName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("sourceName", SourceName), ("sourceUuid", SourceUuid), ("filterName", FilterName));
}
