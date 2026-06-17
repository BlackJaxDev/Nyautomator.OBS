namespace NyautomatorUI.Server.Automation;

public class ObsCreateProfile : ObsRequestReactionBase
{
    public override string Id => "OBS.CreateProfile";
    public override string DisplayName => "OBS: Create Profile";
    public override string Description => "Creates and switches to a new profile.";
    public override string RequestName => "CreateProfile";

    public string ProfileName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("profileName", ProfileName));
}
