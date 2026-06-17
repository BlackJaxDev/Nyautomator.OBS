namespace NyautomatorUI.Server.Automation;

public class ObsOpenInputFiltersDialog : ObsRequestReactionBase
{
    public override string Id => "OBS.OpenInputFiltersDialog";
    public override string DisplayName => "OBS: Open Input Filters Dialog";
    public override string Description => "Opens the filters dialog of an input.";
    public override string RequestName => "OpenInputFiltersDialog";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
