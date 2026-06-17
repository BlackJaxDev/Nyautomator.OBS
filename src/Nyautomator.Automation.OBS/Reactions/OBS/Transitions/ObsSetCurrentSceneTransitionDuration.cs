namespace NyautomatorUI.Server.Automation;

public class ObsSetCurrentSceneTransitionDuration : ObsRequestReactionBase
{
    public override string Id => "OBS.SetCurrentSceneTransitionDuration";
    public override string DisplayName => "OBS: Set Current Scene Transition Duration";
    public override string Description => "Sets the duration of the current scene transition.";
    public override string RequestName => "SetCurrentSceneTransitionDuration";

    public int TransitionDuration { get; set; }

    protected override object? BuildRequestData() => Dict(("transitionDuration", TransitionDuration));
}
