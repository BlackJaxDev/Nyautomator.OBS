namespace NyautomatorUI.Server.Automation;

public class ObsGetVideoSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.GetVideoSettings";
    public override string DisplayName => "OBS: Get Video Settings";
    public override string Description => "Gets current video settings.";
    public override string RequestName => "GetVideoSettings";

    protected override object? BuildRequestData() => null;
}
