namespace NyautomatorUI.Server.Automation;

public sealed class ObsVirtualcamStateChanged : ObsEventAction
{
    public override string EventType => "VirtualcamStateChanged";
    protected override string FriendlyName => "Virtualcam State Changed";
    public override string Description => "The state of the virtualcam output has changed.";
    public override string Id => $"OBS.Outputs.{EventType}";
}
