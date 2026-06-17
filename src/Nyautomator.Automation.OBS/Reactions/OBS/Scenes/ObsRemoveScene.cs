namespace NyautomatorUI.Server.Automation;

public class ObsRemoveScene : ObsRequestReactionBase
{
    public override string Id => "OBS.RemoveScene";
    public override string DisplayName => "OBS: Remove Scene";
    public override string Description => "Removes a scene.";
    public override string RequestName => "RemoveScene";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("sceneName", SceneName), ("sceneUuid", SceneUuid));
}
