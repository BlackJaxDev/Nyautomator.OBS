namespace NyautomatorUI.Server.Automation;

public class ObsGetReplayBufferStatus : ObsRequestReactionBase
{
    public override string Id => "OBS.GetReplayBufferStatus";
    public override string DisplayName => "OBS: Get Replay Buffer Status";
    public override string Description => "Gets the status of the replay buffer output.";
    public override string RequestName => "GetReplayBufferStatus";

    protected override object? BuildRequestData() => null;
}
