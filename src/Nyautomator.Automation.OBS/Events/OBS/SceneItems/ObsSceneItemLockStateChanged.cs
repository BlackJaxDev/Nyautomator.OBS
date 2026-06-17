namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneItemLockStateChanged : ObsEventAction
{
    public override string EventType => "SceneItemLockStateChanged";
    protected override string FriendlyName => "Scene Item Lock State Changed";
    public override string Description => "A scene item's lock state has changed.";
    public override string Id => $"OBS.SceneItems.{EventType}";
}
