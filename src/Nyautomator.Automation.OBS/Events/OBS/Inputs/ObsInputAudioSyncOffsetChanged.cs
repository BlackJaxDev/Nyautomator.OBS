namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputAudioSyncOffsetChanged : ObsEventAction
{
    public override string EventType => "InputAudioSyncOffsetChanged";
    protected override string FriendlyName => "Input Audio Sync Offset Changed";
    public override string Description => "The sync offset of an input has changed.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
