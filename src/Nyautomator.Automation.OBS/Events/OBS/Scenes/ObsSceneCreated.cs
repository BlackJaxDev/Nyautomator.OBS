namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneCreated : ObsEventAction
{
    public override string EventType => "SceneCreated";
    protected override string FriendlyName => "Scene Created";
    public override string Description => "A new scene has been created.";
    public override string Id => $"OBS.Scenes.{EventType}";
}
