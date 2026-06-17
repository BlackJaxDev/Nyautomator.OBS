namespace NyautomatorUI.Server.Automation;

public class ObsSetInputSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputSettings";
    public override string DisplayName => "OBS: Set Input Settings";
    public override string Description => "Sets the settings of an input.";
    public override string RequestName => "SetInputSettings";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string InputSettingsJson { get; set; } = ""; // JSON object
    public bool? Overlay { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("inputName", InputName),
        ("inputUuid", InputUuid),
        ("inputSettings", ParseJson(InputSettingsJson) ?? new System.Collections.Generic.Dictionary<string, object?>()),
        ("overlay", Overlay)
    );
}
