namespace NyautomatorUI.Server.Automation;

public class ObsRemoveSceneItem : ObsRequestReactionBase
{
    public override string Id => "OBS.RemoveSceneItem";
    public override string DisplayName => "OBS: Remove Scene Item";
    public override string Description => "Removes a scene item from a scene.";
    public override string RequestName => "RemoveSceneItem";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId)
    );
}
