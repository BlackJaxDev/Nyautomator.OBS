namespace NyautomatorUI.Server.Automation;

public class ObsSetInputMute : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputMute";
    public override string DisplayName => "OBS: Set Input Mute";
    public override string Description => "Sets the audio mute state of an input.";
    public override string RequestName => "SetInputMute";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public bool InputMuted { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("inputMuted", InputMuted));
}
