namespace NyautomatorUI.Server.Automation;

public class ObsSetInputDeinterlaceFieldOrder : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputDeinterlaceFieldOrder";
    public override string DisplayName => "OBS: Set Input Deinterlace Field Order";
    public override string Description => "Sets the deinterlace field order of an input.";
    public override string RequestName => "SetInputDeinterlaceFieldOrder";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string InputDeinterlaceFieldOrder { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(
        ("inputName", InputName),
        ("inputUuid", InputUuid),
        ("inputDeinterlaceFieldOrder", InputDeinterlaceFieldOrder)
    );
}
