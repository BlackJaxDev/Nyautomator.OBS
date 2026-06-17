namespace NyautomatorUI.Server.Automation;

public class ObsCreateSceneCollection : ObsRequestReactionBase
{
    public override string Id => "OBS.CreateSceneCollection";
    public override string DisplayName => "OBS: Create Scene Collection";
    public override string Description => "Creates and switches to a new scene collection.";
    public override string RequestName => "CreateSceneCollection";

    public string SceneCollectionName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("sceneCollectionName", SceneCollectionName));
}
