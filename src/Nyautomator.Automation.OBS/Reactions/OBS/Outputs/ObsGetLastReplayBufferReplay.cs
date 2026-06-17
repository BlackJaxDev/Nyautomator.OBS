namespace NyautomatorUI.Server.Automation;

public class ObsGetLastReplayBufferReplay : ObsRequestReactionBase
{
    public override string Id => "OBS.GetLastReplayBufferReplay";
    public override string DisplayName => "OBS: Get Last Replay Buffer Replay";
    public override string Description => "Gets the filename of the last replay buffer save file.";
    public override string RequestName => "GetLastReplayBufferReplay";

    protected override object? BuildRequestData() => null;
}
