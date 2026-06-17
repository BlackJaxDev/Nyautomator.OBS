namespace NyautomatorUI.Server.Automation;

public class ObsSetSceneItemLocked : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSceneItemLocked";
    public override string DisplayName => "OBS: Set Scene Item Locked";
    public override string Description => "Sets the lock state of a scene item.";
    public override string RequestName => "SetSceneItemLocked";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }
    public bool SceneItemLocked { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId),
        ("sceneItemLocked", SceneItemLocked)
    );
}
