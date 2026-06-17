namespace NyautomatorUI.Server.Automation;

public class ObsRemoveInput : ObsRequestReactionBase
{
    public override string Id => "OBS.RemoveInput";
    public override string DisplayName => "OBS: Remove Input";
    public override string Description => "Removes an existing input.";
    public override string RequestName => "RemoveInput";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
