namespace NyautomatorUI.Server.Automation;

public sealed class ObsReplayBufferStateChanged : ObsEventAction
{
    public override string EventType => "ReplayBufferStateChanged";
    protected override string FriendlyName => "Replay Buffer State Changed";
    public override string Description => "The state of the replay buffer output has changed.";
    public override string Id => $"OBS.Outputs.{EventType}";
}
