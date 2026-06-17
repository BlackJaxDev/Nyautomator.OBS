namespace NyautomatorUI.Server.Automation;

public class ObsGetOutputStatus : ObsRequestReactionBase
{
    public override string Id => "OBS.GetOutputStatus";
    public override string DisplayName => "OBS: Get Output Status";
    public override string Description => "Gets the status of an output.";
    public override string RequestName => "GetOutputStatus";

    public string OutputName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("outputName", OutputName));
}
