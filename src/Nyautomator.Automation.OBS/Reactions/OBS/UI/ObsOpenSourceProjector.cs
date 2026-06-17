namespace NyautomatorUI.Server.Automation;

public class ObsOpenSourceProjector : ObsRequestReactionBase
{
    public override string Id => "OBS.OpenSourceProjector";
    public override string DisplayName => "OBS: Open Source Projector";
    public override string Description => "Opens a projector for a source.";
    public override string RequestName => "OpenSourceProjector";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public int? MonitorIndex { get; set; }
    public string? ProjectorGeometry { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("monitorIndex", MonitorIndex),
        ("projectorGeometry", ProjectorGeometry)
    );
}
