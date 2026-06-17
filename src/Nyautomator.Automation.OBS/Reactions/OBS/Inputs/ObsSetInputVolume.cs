namespace NyautomatorUI.Server.Automation;

public class ObsSetInputVolume : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputVolume";
    public override string DisplayName => "OBS: Set Input Volume";
    public override string Description => "Sets the volume setting of an input.";
    public override string RequestName => "SetInputVolume";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public double? InputVolumeMul { get; set; }
    public double? InputVolumeDb { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("inputName", InputName),
        ("inputUuid", InputUuid),
        ("inputVolumeMul", InputVolumeMul),
        ("inputVolumeDb", InputVolumeDb)
    );
}
