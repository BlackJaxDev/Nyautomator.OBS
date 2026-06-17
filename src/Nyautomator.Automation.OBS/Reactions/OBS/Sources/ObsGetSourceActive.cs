namespace NyautomatorUI.Server.Automation;

public class ObsGetSourceActive : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSourceActive";
    public override string DisplayName => "OBS: Get Source Active";
    public override string Description => "Gets the active and show state of a source.";
    public override string RequestName => "GetSourceActive";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }

    protected override object? BuildRequestData()
        => Dict(("sourceName", SourceName), ("sourceUuid", SourceUuid));
}
