namespace NyautomatorUI.Server.Automation;

public class ObsGetInputAudioSyncOffset : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputAudioSyncOffset";
    public override string DisplayName => "OBS: Get Input Audio Sync Offset";
    public override string Description => "Gets the audio sync offset of an input.";
    public override string RequestName => "GetInputAudioSyncOffset";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
