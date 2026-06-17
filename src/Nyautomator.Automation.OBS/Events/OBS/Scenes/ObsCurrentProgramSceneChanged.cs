namespace NyautomatorUI.Server.Automation;

public sealed class ObsCurrentProgramSceneChanged : ObsEventAction
{
    public override string EventType => "CurrentProgramSceneChanged";
    protected override string FriendlyName => "Current Program Scene Changed";
    public override string Description => "The current program scene has changed.";
    public override string Id => $"OBS.Scenes.{EventType}";
}
