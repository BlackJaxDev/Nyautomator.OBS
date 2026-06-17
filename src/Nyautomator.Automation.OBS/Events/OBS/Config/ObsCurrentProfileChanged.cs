namespace NyautomatorUI.Server.Automation;

public sealed class ObsCurrentProfileChanged : ObsEventAction
{
    public override string EventType => "CurrentProfileChanged";
    protected override string FriendlyName => "Current Profile Changed";
    public override string Description => "The current profile has changed.";
    public override string Id => $"OBS.Config.{EventType}";
}
