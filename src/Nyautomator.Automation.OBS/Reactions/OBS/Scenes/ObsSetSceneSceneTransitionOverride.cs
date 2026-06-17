namespace NyautomatorUI.Server.Automation;

public class ObsSetSceneSceneTransitionOverride : ObsRequestReactionBase
{
    public override string Id => "OBS.SetSceneSceneTransitionOverride";
    public override string DisplayName => "OBS: Set Scene Transition Override";
    public override string Description => "Sets the scene transition overridden for a scene.";
    public override string RequestName => "SetSceneSceneTransitionOverride";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public string? TransitionName { get; set; }
    public int? TransitionDuration { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("transitionName", TransitionName),
        ("transitionDuration", TransitionDuration)
    );
}
