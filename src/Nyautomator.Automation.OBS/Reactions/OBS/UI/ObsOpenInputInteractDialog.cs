namespace NyautomatorUI.Server.Automation;

public class ObsOpenInputInteractDialog : ObsRequestReactionBase
{
    public override string Id => "OBS.OpenInputInteractDialog";
    public override string DisplayName => "OBS: Open Input Interact Dialog";
    public override string Description => "Opens the interact dialog of an input.";
    public override string RequestName => "OpenInputInteractDialog";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
