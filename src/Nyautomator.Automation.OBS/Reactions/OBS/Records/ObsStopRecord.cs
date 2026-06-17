namespace NyautomatorUI.Server.Automation;

public class ObsStopRecord : ObsRequestReactionBase
{
    public override string Id => "OBS.StopRecord";
    public override string DisplayName => "OBS: Stop Record";
    public override string Description => "Stops the record output.";
    public override string RequestName => "StopRecord";

    protected override object? BuildRequestData() => null;
}
