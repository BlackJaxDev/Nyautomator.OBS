namespace NyautomatorUI.Server.Automation;

public class ObsGetMonitorList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetMonitorList";
    public override string DisplayName => "OBS: Get Monitor List";
    public override string Description => "Gets a list of connected monitors and some information about them.";
    public override string RequestName => "GetMonitorList";

    protected override object? BuildRequestData() => null;
}
