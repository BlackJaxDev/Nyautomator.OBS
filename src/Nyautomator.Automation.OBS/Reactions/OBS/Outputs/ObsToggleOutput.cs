namespace NyautomatorUI.Server.Automation;

public class ObsToggleOutput : ObsRequestReactionBase
{
    public override string Id => "OBS.ToggleOutput";
    public override string DisplayName => "OBS: Toggle Output";
    public override string Description => "Toggles the status of an output.";
    public override string RequestName => "ToggleOutput";

    public string OutputName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("outputName", OutputName));
}
