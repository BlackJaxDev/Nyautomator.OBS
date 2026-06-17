namespace NyautomatorUI.Server.Automation;

public class ObsSaveReplayBuffer : ObsRequestReactionBase
{
    public override string Id => "OBS.SaveReplayBuffer";
    public override string DisplayName => "OBS: Save Replay Buffer";
    public override string Description => "Saves the contents of the replay buffer output.";
    public override string RequestName => "SaveReplayBuffer";

    protected override object? BuildRequestData() => null;
}
