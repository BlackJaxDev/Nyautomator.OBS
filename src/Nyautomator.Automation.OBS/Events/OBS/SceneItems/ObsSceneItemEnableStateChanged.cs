namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneItemEnableStateChanged : ObsEventAction
{
    public override string EventType => "SceneItemEnableStateChanged";
    protected override string FriendlyName => "Scene Item Enable State Changed";
    public override string Description => "A scene item's enable state has changed.";
    public override string Id => $"OBS.SceneItems.{EventType}";
}
