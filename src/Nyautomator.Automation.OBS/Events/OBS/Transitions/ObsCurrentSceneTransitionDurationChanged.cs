namespace NyautomatorUI.Server.Automation;

public sealed class ObsCurrentSceneTransitionDurationChanged : ObsEventAction
{
    public override string EventType => "CurrentSceneTransitionDurationChanged";
    protected override string FriendlyName => "Current Scene Transition Duration Changed";
    public override string Description => "The current scene transition duration has changed.";
    public override string Id => $"OBS.Transitions.{EventType}";
}
