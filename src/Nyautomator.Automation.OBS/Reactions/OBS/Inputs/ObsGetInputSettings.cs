namespace NyautomatorUI.Server.Automation;

public class ObsGetInputSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputSettings";
    public override string DisplayName => "OBS: Get Input Settings";
    public override string Description => "Gets the settings of an input.";
    public override string RequestName => "GetInputSettings";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
