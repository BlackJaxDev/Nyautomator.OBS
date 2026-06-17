namespace NyautomatorUI.Server.Automation;

public class ObsSetInputName : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputName";
    public override string DisplayName => "OBS: Set Input Name";
    public override string Description => "Sets the name of an input.";
    public override string RequestName => "SetInputName";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string NewInputName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("newInputName", NewInputName));
}
