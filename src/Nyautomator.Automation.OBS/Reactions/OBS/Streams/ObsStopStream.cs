namespace NyautomatorUI.Server.Automation;

public class ObsStopStream : ObsRequestReactionBase
{
    public override string Id => "OBS.StopStream";
    public override string DisplayName => "OBS: Stop Stream";
    public override string Description => "Stops the stream output.";
    public override string RequestName => "StopStream";

    protected override object? BuildRequestData() => null;
}
