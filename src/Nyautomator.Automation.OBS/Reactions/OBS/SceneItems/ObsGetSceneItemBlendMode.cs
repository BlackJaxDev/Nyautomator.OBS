namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneItemBlendMode : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneItemBlendMode";
    public override string DisplayName => "OBS: Get Scene Item Blend Mode";
    public override string Description => "Gets the blend mode of a scene item.";
    public override string RequestName => "GetSceneItemBlendMode";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId)
    );
}
