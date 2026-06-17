namespace NyautomatorUI.Server.Automation;

public sealed class ObsSourceFilterEnableStateChanged : ObsEventAction
{
    public override string EventType => "SourceFilterEnableStateChanged";
    protected override string FriendlyName => "Source Filter Enable State Changed";
    public override string Description => "A source filter's enable state has changed.";
    public override string Id => $"OBS.Filters.{EventType}";
}
