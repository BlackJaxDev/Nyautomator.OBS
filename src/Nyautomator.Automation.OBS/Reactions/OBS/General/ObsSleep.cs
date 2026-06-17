namespace NyautomatorUI.Server.Automation;

public class ObsSleep : ObsRequestReactionBase
{
    public override string Id => "OBS.Sleep";
    public override string DisplayName => "OBS: Sleep";
    public override string Description => "Sleeps for a duration or number of frames in batch mode.";
    public override string RequestName => "Sleep";

    public int? SleepMillis { get; set; } = null; // SERIAL_REALTIME
    public int? SleepFrames { get; set; } = null; // SERIAL_FRAME

    protected override object? BuildRequestData()
        => Dict(("sleepMillis", SleepMillis), ("sleepFrames", SleepFrames));
}
