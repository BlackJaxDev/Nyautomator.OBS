namespace NyautomatorUI.Server.Automation;

public class ObsSetInputAudioTracks : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputAudioTracks";
    public override string DisplayName => "OBS: Set Input Audio Tracks";
    public override string Description => "Sets the enable state of audio tracks of an input.";
    public override string RequestName => "SetInputAudioTracks";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string InputAudioTracksJson { get; set; } = ""; // JSON object

    protected override object? BuildRequestData() => Dict(
        ("inputName", InputName),
        ("inputUuid", InputUuid),
        ("inputAudioTracks", ParseJson(InputAudioTracksJson) ?? new System.Collections.Generic.Dictionary<string, object?>())
    );
}
