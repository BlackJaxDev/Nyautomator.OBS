namespace NyautomatorUI.Server.Automation;

public class ObsDuplicateSceneItem : ObsRequestReactionBase
{
    public override string Id => "OBS.DuplicateSceneItem";
    public override string DisplayName => "OBS: Duplicate Scene Item";
    public override string Description => "Duplicates a scene item, copying all transform and crop info.";
    public override string RequestName => "DuplicateSceneItem";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public int SceneItemId { get; set; }
    public string? DestinationSceneName { get; set; }
    public string? DestinationSceneUuid { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sceneItemId", SceneItemId),
        ("destinationSceneName", DestinationSceneName),
        ("destinationSceneUuid", DestinationSceneUuid)
    );
}
