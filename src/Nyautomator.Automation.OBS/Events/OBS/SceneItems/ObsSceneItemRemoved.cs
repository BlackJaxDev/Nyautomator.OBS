namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneItemRemoved : ObsEventAction
{
    public override string EventType => "SceneItemRemoved";
    protected override string FriendlyName => "Scene Item Removed";
    public override string Description => "A scene item has been removed.";
    public override string Id => $"OBS.SceneItems.{EventType}";
}
