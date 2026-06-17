namespace NyautomatorUI.Server.Automation;

public sealed class ObsCurrentSceneCollectionChanged : ObsEventAction
{
    public override string EventType => "CurrentSceneCollectionChanged";
    protected override string FriendlyName => "Current Scene Collection Changed";
    public override string Description => "The current scene collection has changed.";
    public override string Id => $"OBS.Config.{EventType}";
}
