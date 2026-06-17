namespace NyautomatorUI.Server.Automation;

public class ObsRemoveProfile : ObsRequestReactionBase
{
    public override string Id => "OBS.RemoveProfile";
    public override string DisplayName => "OBS: Remove Profile";
    public override string Description => "Removes a profile (switches first if current).";
    public override string RequestName => "RemoveProfile";

    public string ProfileName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("profileName", ProfileName));
}
