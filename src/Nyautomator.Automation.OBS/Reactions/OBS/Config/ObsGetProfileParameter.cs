namespace NyautomatorUI.Server.Automation;

public class ObsGetProfileParameter : ObsRequestReactionBase
{
    public override string Id => "OBS.GetProfileParameter";
    public override string DisplayName => "OBS: Get Profile Parameter";
    public override string Description => "Gets a parameter from the current profile configuration.";
    public override string RequestName => "GetProfileParameter";

    public string ParameterCategory { get; set; } = string.Empty;
    public string ParameterName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("parameterCategory", ParameterCategory), ("parameterName", ParameterName));
}
