namespace NyautomatorUI.Server.Automation;

public class ObsGetInputAudioMonitorType : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputAudioMonitorType";
    public override string DisplayName => "OBS: Get Input Audio Monitor Type";
    public override string Description => "Gets the audio monitor type of an input.";
    public override string RequestName => "GetInputAudioMonitorType";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
