namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneItemCreated : ObsEventAction
{
    public override string EventType => "SceneItemCreated";
    protected override string FriendlyName => "Scene Item Created";
    public override string Description => "A scene item has been created.";
    public override string Id => $"OBS.SceneItems.{EventType}";
}
