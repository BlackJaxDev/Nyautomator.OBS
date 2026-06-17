namespace NyautomatorUI.Server.Automation;

public class ObsStartReplayBuffer : ObsRequestReactionBase
{
    public override string Id => "OBS.StartReplayBuffer";
    public override string DisplayName => "OBS: Start Replay Buffer";
    public override string Description => "Starts the replay buffer output.";
    public override string RequestName => "StartReplayBuffer";

    protected override object? BuildRequestData() => null;
}
