namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneItemList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneItemList";
    public override string DisplayName => "OBS: Get Scene Item List";
    public override string Description => "Gets a list of all scene items in a scene.";
    public override string RequestName => "GetSceneItemList";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("sceneName", SceneName), ("sceneUuid", SceneUuid));
}
