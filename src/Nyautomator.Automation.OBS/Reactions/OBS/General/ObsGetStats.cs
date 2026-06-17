namespace NyautomatorUI.Server.Automation;

public class ObsGetStats : ObsRequestReactionBase
{
    public override string Id => "OBS.GetStats";
    public override string DisplayName => "OBS: Get Stats";
    public override string Description => "Gets OBS stats for the current session.";
    public override string RequestName => "GetStats";
    protected override object? BuildRequestData() => null; // no request fields
}
