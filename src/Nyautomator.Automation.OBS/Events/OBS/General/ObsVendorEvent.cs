namespace NyautomatorUI.Server.Automation;

public sealed class ObsVendorEvent : ObsEventAction
{
    public override string EventType => "VendorEvent";
    protected override string FriendlyName => "Vendor Event";
    public override string Description => "An event has been emitted from a vendor (plugin/script-defined).";
    public override string Id => $"OBS.General.{EventType}";
}
