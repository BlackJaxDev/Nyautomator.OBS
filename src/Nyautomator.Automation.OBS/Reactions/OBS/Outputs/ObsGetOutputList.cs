namespace NyautomatorUI.Server.Automation;

public class ObsGetOutputList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetOutputList";
    public override string DisplayName => "OBS: Get Output List";
    public override string Description => "Gets the list of available outputs.";
    public override string RequestName => "GetOutputList";

    protected override object? BuildRequestData() => null;
}
