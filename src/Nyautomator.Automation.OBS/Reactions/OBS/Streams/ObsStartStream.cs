namespace NyautomatorUI.Server.Automation;

public class ObsStartStream : ObsRequestReactionBase
{
    public override string Id => "OBS.StartStream";
    public override string DisplayName => "OBS: Start Stream";
    public override string Description => "Starts the stream output.";
    public override string RequestName => "StartStream";

    protected override object? BuildRequestData() => null;
}
