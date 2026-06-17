namespace NyautomatorUI.Server.Automation;

public class ObsSetSourceFilterIndex : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSourceFilterIndex";
    public override string DisplayName => "OBS: Set Source Filter Index";
    public override string Description => "Sets the index position of a filter on a source.";
    public override string RequestName => "SetSourceFilterIndex";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string FilterName { get; set; } = string.Empty;
    public int FilterIndex { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("filterName", FilterName),
        ("filterIndex", FilterIndex)
    );
}
