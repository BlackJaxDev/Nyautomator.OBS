namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneCollectionList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneCollectionList";
    public override string DisplayName => "OBS: Get Scene Collection List";
    public override string Description => "Gets all scene collections.";
    public override string RequestName => "GetSceneCollectionList";
    protected override object? BuildRequestData() => null;
}
