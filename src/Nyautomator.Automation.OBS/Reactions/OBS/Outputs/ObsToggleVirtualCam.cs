namespace NyautomatorUI.Server.Automation;

public class ObsToggleVirtualCam : ObsRequestReactionBase
{
    public override string Id => "OBS.ToggleVirtualCam";
    public override string DisplayName => "OBS: Toggle VirtualCam";
    public override string Description => "Toggles the state of the virtualcam output.";
    public override string RequestName => "ToggleVirtualCam";

    protected override object? BuildRequestData() => null;
}
