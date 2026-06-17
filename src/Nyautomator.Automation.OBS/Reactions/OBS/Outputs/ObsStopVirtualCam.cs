namespace NyautomatorUI.Server.Automation;

public class ObsStopVirtualCam : ObsRequestReactionBase
{
    public override string Id => "OBS.StopVirtualCam";
    public override string DisplayName => "OBS: Stop VirtualCam";
    public override string Description => "Stops the virtualcam output.";
    public override string RequestName => "StopVirtualCam";

    protected override object? BuildRequestData() => null;
}
