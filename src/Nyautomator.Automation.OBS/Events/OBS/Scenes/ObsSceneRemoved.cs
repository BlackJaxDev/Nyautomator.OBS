namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneRemoved : ObsEventAction
{
    public override string EventType => "SceneRemoved";
    protected override string FriendlyName => "Scene Removed";
    public override string Description => "A scene has been removed.";
    public override string Id => $"OBS.Scenes.{EventType}";
}
