namespace NyautomatorUI.Server.Automation;

public class ObsSetStudioModeEnabled : ObsRequestReactionBase
{
    public override string Id => "OBS.SetStudioModeEnabled";
    public override string DisplayName => "OBS: Set Studio Mode Enabled";
    public override string Description => "Enables or disables studio mode.";
    public override string RequestName => "SetStudioModeEnabled";

    public bool StudioModeEnabled { get; set; }

    protected override object? BuildRequestData() => Dict(("studioModeEnabled", StudioModeEnabled));
}
