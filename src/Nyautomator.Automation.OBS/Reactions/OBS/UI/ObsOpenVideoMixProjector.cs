namespace NyautomatorUI.Server.Automation;

public class ObsOpenVideoMixProjector : ObsRequestReactionBase
{
    public override string Id => "OBS.OpenVideoMixProjector";
    public override string DisplayName => "OBS: Open Video Mix Projector";
    public override string Description => "Opens a projector for a specific output video mix.";
    public override string RequestName => "OpenVideoMixProjector";

    public string VideoMixType { get; set; } = string.Empty;
    public int? MonitorIndex { get; set; }
    public string? ProjectorGeometry { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("videoMixType", VideoMixType),
        ("monitorIndex", MonitorIndex),
        ("projectorGeometry", ProjectorGeometry)
    );
}
