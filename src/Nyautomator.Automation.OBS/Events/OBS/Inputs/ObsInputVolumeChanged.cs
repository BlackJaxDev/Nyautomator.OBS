namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputVolumeChanged : ObsEventAction
{
    public override string EventType => "InputVolumeChanged";
    protected override string FriendlyName => "Input Volume Changed";
    public override string Description => "An input's volume level has changed.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
