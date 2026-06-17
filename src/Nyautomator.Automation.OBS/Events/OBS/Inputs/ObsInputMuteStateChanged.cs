namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputMuteStateChanged : ObsEventAction
{
    public override string EventType => "InputMuteStateChanged";
    protected override string FriendlyName => "Input Mute State Changed";
    public override string Description => "An input's mute state has changed.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
