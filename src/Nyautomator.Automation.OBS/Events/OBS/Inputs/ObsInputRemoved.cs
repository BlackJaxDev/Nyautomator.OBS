namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputRemoved : ObsEventAction
{
    public override string EventType => "InputRemoved";
    protected override string FriendlyName => "Input Removed";
    public override string Description => "An input has been removed.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
