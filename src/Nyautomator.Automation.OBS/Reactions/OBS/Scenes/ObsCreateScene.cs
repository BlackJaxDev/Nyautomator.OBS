namespace NyautomatorUI.Server.Automation;

public class ObsCreateScene : ObsRequestReactionBase
{
    public override string Id => "OBS.CreateScene";
    public override string DisplayName => "OBS: Create Scene";
    public override string Description => "Creates a new scene.";
    public override string RequestName => "CreateScene";

    public string SceneName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("sceneName", SceneName));
}
