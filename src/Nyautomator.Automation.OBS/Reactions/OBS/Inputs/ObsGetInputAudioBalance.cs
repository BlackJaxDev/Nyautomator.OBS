namespace NyautomatorUI.Server.Automation;

public class ObsGetInputAudioBalance : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputAudioBalance";
    public override string DisplayName => "OBS: Get Input Audio Balance";
    public override string Description => "Gets the audio balance of an input.";
    public override string RequestName => "GetInputAudioBalance";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
