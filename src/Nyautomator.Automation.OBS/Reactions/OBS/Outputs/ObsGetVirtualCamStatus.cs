namespace NyautomatorUI.Server.Automation;

public class ObsGetVirtualCamStatus : ObsRequestReactionBase
{
    public override string Id => "OBS.GetVirtualCamStatus";
    public override string DisplayName => "OBS: Get VirtualCam Status";
    public override string Description => "Gets the status of the virtualcam output.";
    public override string RequestName => "GetVirtualCamStatus";

    protected override object? BuildRequestData() => null;
}
