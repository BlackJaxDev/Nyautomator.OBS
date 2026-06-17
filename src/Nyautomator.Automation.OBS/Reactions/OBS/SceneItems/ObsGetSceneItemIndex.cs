namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneItemIndex : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneItemIndex";
    public override string DisplayName => "OBS: Get Scene Item Index";
    public override string Description => "Gets the index position of a scene item in a scene.";
    public override string RequestName => "GetSceneItemIndex";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId)
    );
}
