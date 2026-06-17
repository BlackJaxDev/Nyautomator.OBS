namespace NyautomatorUI.Server.Automation;

public class ObsSetSourceFilterName : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSourceFilterName";
    public override string DisplayName => "OBS: Set Source Filter Name";
    public override string Description => "Sets the name of a source filter.";
    public override string RequestName => "SetSourceFilterName";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string FilterName { get; set; } = string.Empty;
    public string NewFilterName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("filterName", FilterName),
        ("newFilterName", NewFilterName)
    );
}
