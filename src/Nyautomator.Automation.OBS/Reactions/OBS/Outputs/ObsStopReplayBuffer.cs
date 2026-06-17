namespace NyautomatorUI.Server.Automation;

public class ObsStopReplayBuffer : ObsRequestReactionBase
{
    public override string Id => "OBS.StopReplayBuffer";
    public override string DisplayName => "OBS: Stop Replay Buffer";
    public override string Description => "Stops the replay buffer output.";
    public override string RequestName => "StopReplayBuffer";

    protected override object? BuildRequestData() => null;
}
