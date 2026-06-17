namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneTransitionList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneTransitionList";
    public override string DisplayName => "OBS: Get Scene Transition List";
    public override string Description => "Gets an array of all scene transitions in OBS.";
    public override string RequestName => "GetSceneTransitionList";

    protected override object? BuildRequestData() => null;
}
