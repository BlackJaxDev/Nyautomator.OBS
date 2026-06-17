namespace NyautomatorUI.Server.Automation;

public class ObsSetCurrentSceneTransition : ObsRequestReactionBase
{
    public override string Id => "OBS.SetCurrentSceneTransition";
    public override string DisplayName => "OBS: Set Current Scene Transition";
    public override string Description => "Sets the current scene transition.";
    public override string RequestName => "SetCurrentSceneTransition";

    public string TransitionName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("transitionName", TransitionName));
}
