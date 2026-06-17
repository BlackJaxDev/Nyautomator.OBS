namespace NyautomatorUI.Server.Automation;

public class ObsSetInputDeinterlaceMode : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputDeinterlaceMode";
    public override string DisplayName => "OBS: Set Input Deinterlace Mode";
    public override string Description => "Sets the deinterlace mode of an input.";
    public override string RequestName => "SetInputDeinterlaceMode";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string InputDeinterlaceMode { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("inputDeinterlaceMode", InputDeinterlaceMode));
}
