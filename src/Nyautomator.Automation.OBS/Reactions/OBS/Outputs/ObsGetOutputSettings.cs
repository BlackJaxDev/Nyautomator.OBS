namespace NyautomatorUI.Server.Automation;

public class ObsGetOutputSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.GetOutputSettings";
    public override string DisplayName => "OBS: Get Output Settings";
    public override string Description => "Gets the settings of an output.";
    public override string RequestName => "GetOutputSettings";

    public string OutputName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("outputName", OutputName));
}
