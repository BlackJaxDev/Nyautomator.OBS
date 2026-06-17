namespace NyautomatorUI.Server.Automation;

public class ObsGetGroupList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetGroupList";
    public override string DisplayName => "OBS: Get Group List";
    public override string Description => "Gets the list of groups.";
    public override string RequestName => "GetGroupList";
    protected override object? BuildRequestData() => null;
}
