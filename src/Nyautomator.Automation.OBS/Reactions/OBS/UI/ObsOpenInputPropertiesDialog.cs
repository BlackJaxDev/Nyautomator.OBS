namespace NyautomatorUI.Server.Automation;

public class ObsOpenInputPropertiesDialog : ObsRequestReactionBase
{
    public override string Id => "OBS.OpenInputPropertiesDialog";
    public override string DisplayName => "OBS: Open Input Properties Dialog";
    public override string Description => "Opens the properties dialog of an input.";
    public override string RequestName => "OpenInputPropertiesDialog";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
