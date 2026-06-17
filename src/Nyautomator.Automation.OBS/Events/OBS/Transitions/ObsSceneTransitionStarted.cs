namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneTransitionStarted : ObsEventAction
{
    public override string EventType => "SceneTransitionStarted";
    protected override string FriendlyName => "Scene Transition Started";
    public override string Description => "A scene transition has started.";
    public override string Id => $"OBS.Transitions.{EventType}";
}
