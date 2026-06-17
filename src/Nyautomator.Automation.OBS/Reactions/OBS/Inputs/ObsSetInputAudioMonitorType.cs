namespace NyautomatorUI.Server.Automation;

public class ObsSetInputAudioMonitorType : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputAudioMonitorType";
    public override string DisplayName => "OBS: Set Input Audio Monitor Type";
    public override string Description => "Sets the audio monitor type of an input.";
    public override string RequestName => "SetInputAudioMonitorType";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string MonitorType { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("monitorType", MonitorType));
}
