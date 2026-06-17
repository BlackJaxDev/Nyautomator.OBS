namespace NyautomatorUI.Server.Automation;

public class ObsGetInputMute : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputMute";
    public override string DisplayName => "OBS: Get Input Mute";
    public override string Description => "Gets the audio mute state of an input.";
    public override string RequestName => "GetInputMute";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
