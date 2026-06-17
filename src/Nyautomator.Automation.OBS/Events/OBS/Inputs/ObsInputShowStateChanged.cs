namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputShowStateChanged : ObsEventAction
{
    public override string EventType => "InputShowStateChanged";
    protected override string FriendlyName => "Input Show State Changed";
    public override string Description => "An input's show state has changed (shown by preview/dialog).";
    public override string Id => $"OBS.Inputs.{EventType}";
}
