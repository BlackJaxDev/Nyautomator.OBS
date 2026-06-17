namespace NyautomatorUI.Server.Automation;

public class ObsGetTransitionKindList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetTransitionKindList";
    public override string DisplayName => "OBS: Get Transition Kind List";
    public override string Description => "Gets an array of all available transition kinds.";
    public override string RequestName => "GetTransitionKindList";

    protected override object? BuildRequestData() => null;
}
