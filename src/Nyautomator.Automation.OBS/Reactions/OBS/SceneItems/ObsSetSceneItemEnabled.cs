namespace NyautomatorUI.Server.Automation;

public class ObsSetSceneItemEnabled : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSceneItemEnabled";
    public override string DisplayName => "OBS: Set Scene Item Enabled";
    public override string Description => "Sets the enable state of a scene item.";
    public override string RequestName => "SetSceneItemEnabled";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }
    public bool SceneItemEnabled { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId),
        ("sceneItemEnabled", SceneItemEnabled)
    );
}
