namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneItemEnabled : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneItemEnabled";
    public override string DisplayName => "OBS: Get Scene Item Enabled";
    public override string Description => "Gets the enable state of a scene item.";
    public override string RequestName => "GetSceneItemEnabled";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId)
    );
}
