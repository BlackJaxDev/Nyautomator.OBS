namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputNameChanged : ObsEventAction
{
    public override string EventType => "InputNameChanged";
    protected override string FriendlyName => "Input Name Changed";
    public override string Description => "The name of an input has changed.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
