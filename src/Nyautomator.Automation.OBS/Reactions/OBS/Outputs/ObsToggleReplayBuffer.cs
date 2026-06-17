namespace NyautomatorUI.Server.Automation;

public class ObsToggleReplayBuffer : ObsRequestReactionBase
{
    public override string Id => "OBS.ToggleReplayBuffer";
    public override string DisplayName => "OBS: Toggle Replay Buffer";
    public override string Description => "Toggles the state of the replay buffer output.";
    public override string RequestName => "ToggleReplayBuffer";

    protected override object? BuildRequestData() => null;
}
