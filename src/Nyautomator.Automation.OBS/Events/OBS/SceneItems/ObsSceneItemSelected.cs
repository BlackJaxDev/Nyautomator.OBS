namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneItemSelected : ObsEventAction
{
    public override string EventType => "SceneItemSelected";
    protected override string FriendlyName => "Scene Item Selected";
    public override string Description => "A scene item has been selected in the UI.";
    public override string Id => $"OBS.SceneItems.{EventType}";
}
