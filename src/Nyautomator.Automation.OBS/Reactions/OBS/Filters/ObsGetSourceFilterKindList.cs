namespace NyautomatorUI.Server.Automation;

public class ObsGetSourceFilterKindList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSourceFilterKindList";
    public override string DisplayName => "OBS: Get Source Filter Kind List";
    public override string Description => "Gets an array of all available source filter kinds.";
    public override string RequestName => "GetSourceFilterKindList";

    protected override object? BuildRequestData() => null;
}
