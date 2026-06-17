namespace NyautomatorUI.Server.Automation;

public class ObsGetInputDeinterlaceFieldOrder : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputDeinterlaceFieldOrder";
    public override string DisplayName => "OBS: Get Input Deinterlace Field Order";
    public override string Description => "Gets the deinterlace field order of an input.";
    public override string RequestName => "GetInputDeinterlaceFieldOrder";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
