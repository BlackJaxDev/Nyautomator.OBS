namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputVolumeMeters : ObsEventAction
{
    public override string EventType => "InputVolumeMeters";
    protected override string FriendlyName => "Input Volume Meters";
    public override string Description => "High-volume event providing volume levels of all active inputs every 50 ms.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
