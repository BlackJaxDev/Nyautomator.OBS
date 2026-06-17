namespace NyautomatorUI.Server.Automation;

public sealed class ObsMediaInputPlaybackStarted : ObsEventAction
{
    public override string EventType => "MediaInputPlaybackStarted";
    protected override string FriendlyName => "Media Input Playback Started";
    public override string Description => "A media input has started playing.";
    public override string Id => $"OBS.MediaInputs.{EventType}";
}
