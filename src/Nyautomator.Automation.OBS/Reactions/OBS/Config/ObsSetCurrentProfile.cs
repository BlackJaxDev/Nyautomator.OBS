namespace NyautomatorUI.Server.Automation;

public class ObsSetCurrentProfile : ObsRequestReactionBase
{
    public override string Id => "OBS.SetCurrentProfile";
    public override string DisplayName => "OBS: Set Current Profile";
    public override string Description => "Switches to a profile.";
    public override string RequestName => "SetCurrentProfile";

    public string ProfileName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("profileName", ProfileName));
}
