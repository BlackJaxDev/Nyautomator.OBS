namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputActiveStateChanged : ObsEventAction
{
    public override string EventType => "InputActiveStateChanged";
    protected override string FriendlyName => "Input Active State Changed";
    public override string Description => "An input's active state has changed (shown by program).";
    public override string Id => $"OBS.Inputs.{EventType}";
}
