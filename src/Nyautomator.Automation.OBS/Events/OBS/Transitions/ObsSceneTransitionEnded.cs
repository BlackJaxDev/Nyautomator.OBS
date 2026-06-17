namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneTransitionEnded : ObsEventAction
{
    public override string EventType => "SceneTransitionEnded";
    protected override string FriendlyName => "Scene Transition Ended";
    public override string Description => "A scene transition has completed fully.";
    public override string Id => $"OBS.Transitions.{EventType}";
}
