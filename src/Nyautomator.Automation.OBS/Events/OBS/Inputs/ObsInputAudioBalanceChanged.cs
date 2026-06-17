namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputAudioBalanceChanged : ObsEventAction
{
    public override string EventType => "InputAudioBalanceChanged";
    protected override string FriendlyName => "Input Audio Balance Changed";
    public override string Description => "The audio balance value of an input has changed.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
