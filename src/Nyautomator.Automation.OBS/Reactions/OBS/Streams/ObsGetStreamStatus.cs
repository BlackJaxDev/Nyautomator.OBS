namespace NyautomatorUI.Server.Automation;

public class ObsGetStreamStatus : ObsRequestReactionBase
{
    public override string Id => "OBS.GetStreamStatus";
    public override string DisplayName => "OBS: Get Stream Status";
    public override string Description => "Gets the status of the stream output.";
    public override string RequestName => "GetStreamStatus";

    protected override object? BuildRequestData() => null;
}
