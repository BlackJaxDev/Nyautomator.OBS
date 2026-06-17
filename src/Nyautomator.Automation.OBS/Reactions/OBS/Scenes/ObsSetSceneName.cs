namespace NyautomatorUI.Server.Automation;

public class ObsSetSceneName : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSceneName";
    public override string DisplayName => "OBS: Set Scene Name";
    public override string Description => "Sets the name of a scene.";
    public override string RequestName => "SetSceneName";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public string NewSceneName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("sceneName", SceneName), ("sceneUuid", SceneUuid), ("newSceneName", NewSceneName));
}
