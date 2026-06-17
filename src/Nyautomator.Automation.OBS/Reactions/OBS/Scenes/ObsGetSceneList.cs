namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneList";
    public override string DisplayName => "OBS: Get Scene List";
    public override string Description => "Gets the list of scenes.";
    public override string RequestName => "GetSceneList";
    protected override object? BuildRequestData() => null;
}
