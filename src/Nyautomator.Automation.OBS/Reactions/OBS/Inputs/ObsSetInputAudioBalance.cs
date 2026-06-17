namespace NyautomatorUI.Server.Automation;

public class ObsSetInputAudioBalance : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputAudioBalance";
    public override string DisplayName => "OBS: Set Input Audio Balance";
    public override string Description => "Sets the audio balance of an input.";
    public override string RequestName => "SetInputAudioBalance";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public double InputAudioBalance { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("inputAudioBalance", InputAudioBalance));
}
