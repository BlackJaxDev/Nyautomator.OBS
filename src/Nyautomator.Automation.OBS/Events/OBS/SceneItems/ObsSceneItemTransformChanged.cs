namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneItemTransformChanged : ObsEventAction
{
    public override string EventType => "SceneItemTransformChanged";
    protected override string FriendlyName => "Scene Item Transform Changed";
    public override string Description => "The transform/crop of a scene item has changed.";
    public override string Id => $"OBS.SceneItems.{EventType}";
}
