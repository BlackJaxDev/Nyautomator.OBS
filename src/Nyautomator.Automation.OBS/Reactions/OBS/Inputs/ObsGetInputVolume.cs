namespace NyautomatorUI.Server.Automation;

public class ObsGetInputVolume : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputVolume";
    public override string DisplayName => "OBS: Get Input Volume";
    public override string Description => "Gets the current volume of an input.";
    public override string RequestName => "GetInputVolume";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
