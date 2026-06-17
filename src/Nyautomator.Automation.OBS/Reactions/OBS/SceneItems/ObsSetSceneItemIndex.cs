namespace NyautomatorUI.Server.Automation;

public class ObsSetSceneItemIndex : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSceneItemIndex";
    public override string DisplayName => "OBS: Set Scene Item Index";
    public override string Description => "Sets the index position of a scene item in a scene.";
    public override string RequestName => "SetSceneItemIndex";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }
    public int SceneItemIndex { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId),
        ("sceneItemIndex", SceneItemIndex)
    );
}
