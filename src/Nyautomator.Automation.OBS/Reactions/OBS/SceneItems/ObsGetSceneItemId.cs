namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneItemId : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneItemId";
    public override string DisplayName => "OBS: Get Scene Item Id";
    public override string Description => "Searches a scene for a source, and returns its id.";
    public override string RequestName => "GetSceneItemId";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public int? SearchOffset { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("sourceName", SourceName),
        ("searchOffset", SearchOffset)
    );
}
