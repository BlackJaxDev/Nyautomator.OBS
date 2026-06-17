namespace NyautomatorUI.Server.Automation;

public class ObsStartOutput : ObsRequestReactionBase
{
    public override string Id => "OBS.StartOutput";
    public override string DisplayName => "OBS: Start Output";
    public override string Description => "Starts an output.";
    public override string RequestName => "StartOutput";

    public string OutputName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("outputName", OutputName));
}
