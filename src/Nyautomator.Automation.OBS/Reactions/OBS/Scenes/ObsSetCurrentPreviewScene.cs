namespace NyautomatorUI.Server.Automation;

public class ObsSetCurrentPreviewScene : ObsRequestReactionBase
{
    public override string Id => "OBS.SetCurrentPreviewScene";
    public override string DisplayName => "OBS: Set Current Preview Scene";
    public override string Description => "Sets the current preview scene.";
    public override string RequestName => "SetCurrentPreviewScene";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("sceneName", SceneName), ("sceneUuid", SceneUuid));
}
