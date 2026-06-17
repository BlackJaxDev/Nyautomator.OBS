namespace NyautomatorUI.Server.Automation;

public class ObsSetCurrentSceneTransitionSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.SetCurrentSceneTransitionSettings";
    public override string DisplayName => "OBS: Set Current Scene Transition Settings";
    public override string Description => "Sets the settings of the current scene transition.";
    public override string RequestName => "SetCurrentSceneTransitionSettings";

    public string TransitionSettingsJson { get; set; } = ""; // JSON object
    public bool? Overlay { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("transitionSettings", ParseJson(TransitionSettingsJson) ?? new System.Collections.Generic.Dictionary<string, object?>()),
        ("overlay", Overlay)
    );
}
