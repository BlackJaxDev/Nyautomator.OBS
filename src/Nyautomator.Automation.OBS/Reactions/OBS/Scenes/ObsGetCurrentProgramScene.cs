namespace NyautomatorUI.Server.Automation;

public class ObsGetCurrentProgramScene : ObsRequestReactionBase
{
    public override string Id => "OBS.GetCurrentProgramScene";
    public override string DisplayName => "OBS: Get Current Program Scene";
    public override string Description => "Gets the current program scene.";
    public override string RequestName => "GetCurrentProgramScene";
    protected override object? BuildRequestData() => null;
}
