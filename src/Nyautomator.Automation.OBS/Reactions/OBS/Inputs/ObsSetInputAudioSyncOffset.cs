namespace NyautomatorUI.Server.Automation;

public class ObsSetInputAudioSyncOffset : ObsRequestReactionBase
{
    public override string Id => "OBS.SetInputAudioSyncOffset";
    public override string DisplayName => "OBS: Set Input Audio Sync Offset";
    public override string Description => "Sets the audio sync offset of an input.";
    public override string RequestName => "SetInputAudioSyncOffset";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public int InputAudioSyncOffset { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("inputAudioSyncOffset", InputAudioSyncOffset));
}
