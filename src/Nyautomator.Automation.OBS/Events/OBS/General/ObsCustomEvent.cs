namespace NyautomatorUI.Server.Automation;

public sealed class ObsCustomEvent : ObsEventAction
{
    public override string EventType => "CustomEvent";
    protected override string FriendlyName => "Custom Event";
    public override string Description => "Custom event emitted by BroadcastCustomEvent.";
    public override string Id => $"OBS.General.{EventType}";
}
