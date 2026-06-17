namespace NyautomatorUI.Server.Automation;

public class ObsGetCurrentPreviewScene : ObsRequestReactionBase
{
    public override string Id => "OBS.GetCurrentPreviewScene";
    public override string DisplayName => "OBS: Get Current Preview Scene";
    public override string Description => "Gets the current preview scene.";
    public override string RequestName => "GetCurrentPreviewScene";
    protected override object? BuildRequestData() => null;
}
