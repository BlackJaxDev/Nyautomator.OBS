namespace NyautomatorUI.Server.Automation;

public class ObsGetVersion : ObsRequestReactionBase
{
    public override string Id => "OBS.GetVersion";
    public override string DisplayName => "OBS: Get Version";
    public override string Description => "Gets OBS, obs-websocket, and RPC version info.";
    public override string RequestName => "GetVersion";
    protected override object? BuildRequestData() => null; // no request fields
}
