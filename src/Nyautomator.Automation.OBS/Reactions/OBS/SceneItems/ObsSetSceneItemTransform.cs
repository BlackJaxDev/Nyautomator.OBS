namespace NyautomatorUI.Server.Automation;

public class ObsSetSceneItemTransform : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSceneItemTransform";
    public override string DisplayName => "OBS: Set Scene Item Transform";
    public override string Description => "Sets the transform and crop info of a scene item.";
    public override string RequestName => "SetSceneItemTransform";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }
    public string SceneItemTransformJson { get; set; } = "";

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId),
        ("sceneItemTransform", ParseJson(SceneItemTransformJson) ?? new System.Collections.Generic.Dictionary<string, object?>())
    );
}
