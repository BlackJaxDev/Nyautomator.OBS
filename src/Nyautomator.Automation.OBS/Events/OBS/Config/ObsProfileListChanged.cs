namespace NyautomatorUI.Server.Automation;

public sealed class ObsProfileListChanged : ObsEventAction
{
    public override string EventType => "ProfileListChanged";
    protected override string FriendlyName => "Profile List Changed";
    public override string Description => "The profile list has changed.";
    public override string Id => $"OBS.Config.{EventType}";
}
