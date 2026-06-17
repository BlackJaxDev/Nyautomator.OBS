namespace NyautomatorUI.Server.Automation;

public class ObsSetSourceFilterEnabled : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSourceFilterEnabled";
    public override string DisplayName => "OBS: Set Source Filter Enabled";
    public override string Description => "Sets the enable state of a source filter.";
    public override string RequestName => "SetSourceFilterEnabled";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string FilterName { get; set; } = string.Empty;
    public bool FilterEnabled { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("filterName", FilterName),
        ("filterEnabled", FilterEnabled)
    );
}
