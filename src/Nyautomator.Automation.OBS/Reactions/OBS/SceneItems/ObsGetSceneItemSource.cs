namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneItemSource : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneItemSource";
    public override string DisplayName => "OBS: Get Scene Item Source";
    public override string Description => "Gets the source associated with a scene item.";
    public override string RequestName => "GetSceneItemSource";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId)
    );
}
