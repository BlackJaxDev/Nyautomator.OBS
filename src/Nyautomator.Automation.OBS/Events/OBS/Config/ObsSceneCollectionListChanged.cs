namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneCollectionListChanged : ObsEventAction
{
    public override string EventType => "SceneCollectionListChanged";
    protected override string FriendlyName => "Scene Collection List Changed";
    public override string Description => "The scene collection list has changed.";
    public override string Id => $"OBS.Config.{EventType}";
}
