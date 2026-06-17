namespace NyautomatorUI.Server.Automation;

public sealed class ObsSceneNameChanged : ObsEventAction
{
    public override string EventType => "SceneNameChanged";
    protected override string FriendlyName => "Scene Name Changed";
    public override string Description => "The name of a scene has changed.";
    public override string Id => $"OBS.Scenes.{EventType}";
}
