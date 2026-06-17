namespace NyautomatorUI.Server.Automation;

public class ObsCreateInput : ObsRequestReactionBase
{
    public override string Id => "OBS.CreateInput";
    public override string DisplayName => "OBS: Create Input";
    public override string Description => "Creates a new input and adds it as a scene item to the specified scene.";
    public override string RequestName => "CreateInput";

    public string? SceneName { get; set; }
    public string? SceneUuid { get; set; }
    public string InputName { get; set; } = string.Empty;
    public string InputKind { get; set; } = string.Empty;
    public string? InputSettingsJson { get; set; } = ""; // JSON object
    public bool? SceneItemEnabled { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sceneName", SceneName),
        ("sceneUuid", SceneUuid),
        ("inputName", InputName),
        ("inputKind", InputKind),
        ("inputSettings", ParseJson(InputSettingsJson) ?? new System.Collections.Generic.Dictionary<string, object?>()),
        ("sceneItemEnabled", SceneItemEnabled)
    );
}
