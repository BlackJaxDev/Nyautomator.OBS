namespace NyautomatorUI.Server.Automation;

public sealed class ObsStreamStateChanged : ObsEventAction
{
    public override string EventType => "StreamStateChanged";
    protected override string FriendlyName => "Stream State Changed";
    public override string Description => "The state of the stream output has changed.";
    public override string Id => $"OBS.Outputs.{EventType}";
}
