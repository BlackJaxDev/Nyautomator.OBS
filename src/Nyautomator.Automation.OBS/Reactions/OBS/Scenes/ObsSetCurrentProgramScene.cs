namespace NyautomatorUI.Server.Automation;

public class ObsSetCurrentProgramScene : ObsRequestReactionBase
{
    public override string Id => "OBS.SetCurrentProgramScene";
    public override string DisplayName => "OBS: Set Current Program Scene";
    public override string Description => "Sets the current program scene.";
    public override string RequestName => "SetCurrentProgramScene";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("sceneName", SceneName), ("sceneUuid", SceneUuid));
}
