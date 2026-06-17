namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneTransitionVideoEnded : ObsEventAction
{
    public override string EventType => "SceneTransitionVideoEnded";
    protected override string FriendlyName => "Scene Transition Video Ended";
    public override string Description => "A scene transition's video has completed fully (e.g., stinger end).";
    public override string Id => $"OBS.Transitions.{EventType}";
}
