namespace NyautomatorUI.Server.Automation;

public sealed class ObsCurrentSceneCollectionChanging : ObsEventAction
{
    public override string EventType => "CurrentSceneCollectionChanging";
    protected override string FriendlyName => "Current Scene Collection Changing";
    public override string Description => "The current scene collection has begun changing.";
    public override string Id => $"OBS.Config.{EventType}";
}
