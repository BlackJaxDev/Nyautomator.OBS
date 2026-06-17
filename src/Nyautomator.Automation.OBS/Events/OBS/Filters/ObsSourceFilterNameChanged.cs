namespace NyautomatorUI.Server.Automation;

public sealed class ObsSourceFilterNameChanged : ObsEventAction
{
    public override string EventType => "SourceFilterNameChanged";
    protected override string FriendlyName => "Source Filter Name Changed";
    public override string Description => "The name of a source filter has changed.";
    public override string Id => $"OBS.Filters.{EventType}";
}
