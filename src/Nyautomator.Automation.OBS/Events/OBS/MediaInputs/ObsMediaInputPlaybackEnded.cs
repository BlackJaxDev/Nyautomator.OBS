namespace NyautomatorUI.Server.Automation;

public sealed class ObsMediaInputPlaybackEnded : ObsEventAction
{
    public override string EventType => "MediaInputPlaybackEnded";
    protected override string FriendlyName => "Media Input Playback Ended";
    public override string Description => "A media input has finished playing.";
    public override string Id => $"OBS.MediaInputs.{EventType}";
}
