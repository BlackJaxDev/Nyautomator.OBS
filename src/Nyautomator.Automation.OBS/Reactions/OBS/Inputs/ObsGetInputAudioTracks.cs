namespace NyautomatorUI.Server.Automation;

public class ObsGetInputAudioTracks : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputAudioTracks";
    public override string DisplayName => "OBS: Get Input Audio Tracks";
    public override string Description => "Gets the enable state of all audio tracks of an input.";
    public override string RequestName => "GetInputAudioTracks";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
