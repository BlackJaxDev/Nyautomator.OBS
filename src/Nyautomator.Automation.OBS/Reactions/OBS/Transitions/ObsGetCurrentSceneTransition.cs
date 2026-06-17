namespace NyautomatorUI.Server.Automation;

public class ObsGetCurrentSceneTransition : ObsRequestReactionBase
{
    public override string Id => "OBS.GetCurrentSceneTransition";
    public override string DisplayName => "OBS: Get Current Scene Transition";
    public override string Description => "Gets information about the current scene transition.";
    public override string RequestName => "GetCurrentSceneTransition";

    protected override object? BuildRequestData() => null;
}
