namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneItemLocked : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneItemLocked";
    public override string DisplayName => "OBS: Get Scene Item Locked";
    public override string Description => "Gets the lock state of a scene item.";
    public override string RequestName => "GetSceneItemLocked";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId)
    );
}
