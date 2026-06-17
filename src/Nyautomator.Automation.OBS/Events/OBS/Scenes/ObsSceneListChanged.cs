namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneListChanged : ObsEventAction
{
    public override string EventType => "SceneListChanged";
    protected override string FriendlyName => "Scene List Changed";
    public override string Description => "The list of scenes has changed.";
    public override string Id => $"OBS.Scenes.{EventType}";
}
