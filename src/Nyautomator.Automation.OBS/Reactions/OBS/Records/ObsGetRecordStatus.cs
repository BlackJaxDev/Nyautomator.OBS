namespace NyautomatorUI.Server.Automation;

public class ObsGetRecordStatus : ObsRequestReactionBase
{
    public override string Id => "OBS.GetRecordStatus";
    public override string DisplayName => "OBS: Get Record Status";
    public override string Description => "Gets the status of the record output.";
    public override string RequestName => "GetRecordStatus";

    protected override object? BuildRequestData() => null;
}
