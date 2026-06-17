namespace NyautomatorUI.Server.Automation;

public class ObsSetProfileParameter : ObsRequestReactionBase
{
    public override string Id => "OBS.SetProfileParameter";
    public override string DisplayName => "OBS: Set Profile Parameter";
    public override string Description => "Sets a parameter value in the current profile configuration.";
    public override string RequestName => "SetProfileParameter";

    public string ParameterCategory { get; set; } = string.Empty;
    public string ParameterName { get; set; } = string.Empty;
    public string? ParameterValue { get; set; } = null; // null to delete

    protected override object? BuildRequestData() => Dict(("parameterCategory", ParameterCategory), ("parameterName", ParameterName), ("parameterValue", ParameterValue));
}
