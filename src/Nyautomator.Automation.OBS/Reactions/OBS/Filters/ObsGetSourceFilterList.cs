namespace NyautomatorUI.Server.Automation;

public class ObsGetSourceFilterList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSourceFilterList";
    public override string DisplayName => "OBS: Get Source Filter List";
    public override string Description => "Gets an array of all of a source's filters.";
    public override string RequestName => "GetSourceFilterList";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("sourceName", SourceName), ("sourceUuid", SourceUuid));
}
