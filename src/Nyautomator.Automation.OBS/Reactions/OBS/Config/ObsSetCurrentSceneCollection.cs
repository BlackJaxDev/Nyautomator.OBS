namespace NyautomatorUI.Server.Automation;

public class ObsSetCurrentSceneCollection : ObsRequestReactionBase
{
    public override string Id => "OBS.SetCurrentSceneCollection";
    public override string DisplayName => "OBS: Set Current Scene Collection";
    public override string Description => "Switches to a scene collection.";
    public override string RequestName => "SetCurrentSceneCollection";

    public string SceneCollectionName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("sceneCollectionName", SceneCollectionName));
}
