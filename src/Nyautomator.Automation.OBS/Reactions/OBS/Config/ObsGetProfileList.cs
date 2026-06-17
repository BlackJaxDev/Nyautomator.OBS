namespace NyautomatorUI.Server.Automation;

public class ObsGetProfileList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetProfileList";
    public override string DisplayName => "OBS: Get Profile List";
    public override string Description => "Gets all profiles.";
    public override string RequestName => "GetProfileList";
    protected override object? BuildRequestData() => null;
}
