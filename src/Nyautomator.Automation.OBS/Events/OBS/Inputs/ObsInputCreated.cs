namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputCreated : ObsEventAction
{
    public override string EventType => "InputCreated";
    protected override string FriendlyName => "Input Created";
    public override string Description => "An input has been created.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
