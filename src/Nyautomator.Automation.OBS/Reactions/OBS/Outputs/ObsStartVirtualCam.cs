namespace NyautomatorUI.Server.Automation;

public class ObsStartVirtualCam : ObsRequestReactionBase
{
    public override string Id => "OBS.StartVirtualCam";
    public override string DisplayName => "OBS: Start VirtualCam";
    public override string Description => "Starts the virtualcam output.";
    public override string RequestName => "StartVirtualCam";

    protected override object? BuildRequestData() => null;
}
