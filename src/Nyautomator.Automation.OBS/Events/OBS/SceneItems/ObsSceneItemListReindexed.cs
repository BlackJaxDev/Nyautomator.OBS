namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneItemListReindexed : ObsEventAction
{
    public override string EventType => "SceneItemListReindexed";
    protected override string FriendlyName => "Scene Item List Reindexed";
    public override string Description => "A scene's item list has been reindexed.";
    public override string Id => $"OBS.SceneItems.{EventType}";
}
