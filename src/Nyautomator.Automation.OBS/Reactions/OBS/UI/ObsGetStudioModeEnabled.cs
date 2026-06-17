namespace NyautomatorUI.Server.Automation;

public class ObsGetStudioModeEnabled : ObsRequestReactionBase
{
    public override string Id => "OBS.GetStudioModeEnabled";
    public override string DisplayName => "OBS: Get Studio Mode Enabled";
    public override string Description => "Gets whether studio mode is enabled.";
    public override string RequestName => "GetStudioModeEnabled";

    protected override object? BuildRequestData() => null;
}
