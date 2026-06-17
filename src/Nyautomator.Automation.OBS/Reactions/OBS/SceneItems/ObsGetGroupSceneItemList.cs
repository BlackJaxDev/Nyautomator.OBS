namespace NyautomatorUI.Server.Automation;

public class ObsGetGroupSceneItemList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetGroupSceneItemList";
    public override string DisplayName => "OBS: Get Group Scene Item List";
    public override string Description => "Gets a list of all scene items in a group.";
    public override string RequestName => "GetGroupSceneItemList";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("sceneName", SceneName), ("sceneUuid", SceneUuid));
}
