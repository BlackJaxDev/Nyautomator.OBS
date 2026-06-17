namespace NyautomatorUI.Server.Automation;

public sealed class ObsExitStarted : ObsEventAction
{
    public override string EventType => "ExitStarted";
    protected override string FriendlyName => "Exit Started";
    public override string Description => "OBS has begun the shutdown process.";
    public override string Id => $"OBS.General.{EventType}";
}
