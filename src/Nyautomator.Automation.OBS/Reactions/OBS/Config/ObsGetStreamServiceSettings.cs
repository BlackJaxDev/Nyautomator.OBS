namespace NyautomatorUI.Server.Automation;

public class ObsGetStreamServiceSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.GetStreamServiceSettings";
    public override string DisplayName => "OBS: Get Stream Service Settings";
    public override string Description => "Gets current stream service settings.";
    public override string RequestName => "GetStreamServiceSettings";
    protected override object? BuildRequestData() => null;
}
