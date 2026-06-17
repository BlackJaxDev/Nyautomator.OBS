namespace NyautomatorUI.Server.Automation;

public class ObsSetSceneItemBlendMode : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSceneItemBlendMode";
    public override string DisplayName => "OBS: Set Scene Item Blend Mode";
    public override string Description => "Sets the blend mode of a scene item.";
    public override string RequestName => "SetSceneItemBlendMode";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }
    public string SceneItemBlendMode { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId),
        ("sceneItemBlendMode", SceneItemBlendMode)
    );
}
