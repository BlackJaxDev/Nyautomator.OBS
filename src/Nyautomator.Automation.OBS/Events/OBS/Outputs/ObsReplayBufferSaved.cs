namespace NyautomatorUI.Server.Automation;

public sealed class ObsReplayBufferSaved : ObsEventAction
{
    public override string EventType => "ReplayBufferSaved";
    protected override string FriendlyName => "Replay Buffer Saved";
    public override string Description => "The replay buffer has been saved.";
    public override string Id => $"OBS.Outputs.{EventType}";
}
