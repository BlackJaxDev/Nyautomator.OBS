namespace NyautomatorUI.Server.Automation;

public sealed class ObsCurrentPreviewSceneChanged : ObsEventAction
{
    public override string EventType => "CurrentPreviewSceneChanged";
    protected override string FriendlyName => "Current Preview Scene Changed";
    public override string Description => "The current preview scene has changed.";
    public override string Id => $"OBS.Scenes.{EventType}";
}
