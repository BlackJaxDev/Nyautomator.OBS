namespace NyautomatorUI.Server.Automation;

public class ObsSetOutputSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.SetOutputSettings";
    public override string DisplayName => "OBS: Set Output Settings";
    public override string Description => "Sets the settings of an output.";
    public override string RequestName => "SetOutputSettings";

    public string OutputName { get; set; } = string.Empty;
    public string OutputSettingsJson { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(
        ("outputName", OutputName),
        ("outputSettings", ParseJson(OutputSettingsJson) ?? new System.Collections.Generic.Dictionary<string, object?>())
    );
}
