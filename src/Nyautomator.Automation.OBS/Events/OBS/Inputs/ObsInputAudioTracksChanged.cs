namespace NyautomatorUI.Server.Automation;

public sealed class ObsInputAudioTracksChanged : ObsEventAction
{
    public override string EventType => "InputAudioTracksChanged";
    protected override string FriendlyName => "Input Audio Tracks Changed";
    public override string Description => "The audio tracks of an input have changed.";
    public override string Id => $"OBS.Inputs.{EventType}";
}
