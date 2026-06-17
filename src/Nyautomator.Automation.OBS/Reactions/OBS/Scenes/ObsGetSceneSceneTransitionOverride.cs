namespace NyautomatorUI.Server.Automation;

public class ObsGetSceneSceneTransitionOverride : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSceneSceneTransitionOverride";
    public override string DisplayName => "OBS: Get Scene Transition Override";
    public override string Description => "Gets the scene transition overridden for a scene.";
    public override string RequestName => "GetSceneSceneTransitionOverride";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("sceneName", SceneName), ("sceneUuid", SceneUuid));
}
