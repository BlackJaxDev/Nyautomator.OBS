namespace NyautomatorUI.Server.Automation;

public sealed class ObsSourceFilterCreated : ObsEventAction
{
    public override string EventType => "SourceFilterCreated";
    protected override string FriendlyName => "Source Filter Created";
    public override string Description => "A filter has been added to a source.";
    public override string Id => $"OBS.Filters.{EventType}";
}
