namespace NyautomatorUI.Server.Automation;

public sealed class ObsCurrentProfileChanging : ObsEventAction
{
    public override string EventType => "CurrentProfileChanging";
    protected override string FriendlyName => "Current Profile Changing";
    public override string Description => "The current profile has begun changing.";
    public override string Id => $"OBS.Config.{EventType}";
}
