namespace NyautomatorUI.Server.Automation;

public class ObsToggleInputMute : ObsRequestReactionBase
{
    public override string Id => "OBS.ToggleInputMute";
    public override string DisplayName => "OBS: Toggle Input Mute";
    public override string Description => "Toggles the audio mute state of an input.";
    public override string RequestName => "ToggleInputMute";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
