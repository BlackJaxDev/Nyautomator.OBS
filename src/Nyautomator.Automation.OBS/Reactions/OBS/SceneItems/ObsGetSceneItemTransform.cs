namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneItemTransform : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneItemTransform";
    public override string DisplayName => "OBS: Get Scene Item Transform";
    public override string Description => "Gets the transform and crop info of a scene item.";
    public override string RequestName => "GetSceneItemTransform";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId)
    );
}
