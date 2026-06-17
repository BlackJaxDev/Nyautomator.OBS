namespace NyautomatorUI.Server.Automation;

public sealed class ObsSourceFilterRemoved : ObsEventAction
{
    public override string EventType => "SourceFilterRemoved";
    protected override string FriendlyName => "Source Filter Removed";
    public override string Description => "A filter has been removed from a source.";
    public override string Id => $"OBS.Filters.{EventType}";
}
