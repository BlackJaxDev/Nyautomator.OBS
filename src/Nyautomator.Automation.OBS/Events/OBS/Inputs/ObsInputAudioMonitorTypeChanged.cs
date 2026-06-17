namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputAudioMonitorTypeChanged : ObsEventAction
{
    public override string EventType => "InputAudioMonitorTypeChanged";
    protected override string FriendlyName => "Input Audio Monitor Type Changed";
    public override string Description => "The monitor type of an input has changed.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
