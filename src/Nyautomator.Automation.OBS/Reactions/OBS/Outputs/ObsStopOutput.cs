namespace NyautomatorUI.Server.Automation;

public class ObsStopOutput : ObsRequestReactionBase
{
    public override string Id => "OBS.StopOutput";
    public override string DisplayName => "OBS: Stop Output";
    public override string Description => "Stops an output.";
    public override string RequestName => "StopOutput";

    public string OutputName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("outputName", OutputName));
}
