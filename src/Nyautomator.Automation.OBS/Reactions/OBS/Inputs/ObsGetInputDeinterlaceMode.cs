namespace NyautomatorUI.Server.Automation;

public class ObsGetInputDeinterlaceMode : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputDeinterlaceMode";
    public override string DisplayName => "OBS: Get Input Deinterlace Mode";
    public override string Description => "Gets the deinterlace mode of an input.";
    public override string RequestName => "GetInputDeinterlaceMode";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
