namespace NyautomatorUI.Server.Automation;

public sealed class ObsSourceFilterListReindexed : ObsEventAction
{
    public override string EventType => "SourceFilterListReindexed";
    protected override string FriendlyName => "Source Filter List Reindexed";
    public override string Description => "A source's filter list has been reindexed.";
    public override string Id => $"OBS.Filters.{EventType}";
}
