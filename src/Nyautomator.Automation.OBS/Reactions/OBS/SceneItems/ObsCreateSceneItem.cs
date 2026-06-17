namespace NyautomatorUI.Server.Automation;

public class ObsCreateSceneItem : ObsRequestReactionBase
{
    public override string Id => "OBS.CreateSceneItem";
    public override string DisplayName => "OBS: Create Scene Item";
    public override string Description => "Creates a new scene item using a source.";
    public override string RequestName => "CreateSceneItem";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public bool? SceneItemEnabled { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("sceneItemEnabled", SceneItemEnabled)
    );
}
