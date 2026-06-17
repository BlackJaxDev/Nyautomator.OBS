namespace NyautomatorUI.Server.Automation;

public class ObsGetInputKindList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputKindList";
    public override string DisplayName => "OBS: Get Input Kind List";
    public override string Description => "Gets an array of all available input kinds in OBS.";
    public override string RequestName => "GetInputKindList";

    public bool? Unversioned { get; set; }

    protected override object? BuildRequestData() => Dict(("unversioned", Unversioned));
}
