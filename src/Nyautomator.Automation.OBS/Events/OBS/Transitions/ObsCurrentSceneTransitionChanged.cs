namespace NyautomatorUI.Server.Automation;

public sealed class ObsCurrentSceneTransitionChanged : ObsEventAction
{
    public override string EventType => "CurrentSceneTransitionChanged";
    protected override string FriendlyName => "Current Scene Transition Changed";
    public override string Description => "The current scene transition has changed.";
    public override string Id => $"OBS.Transitions.{EventType}";
}
