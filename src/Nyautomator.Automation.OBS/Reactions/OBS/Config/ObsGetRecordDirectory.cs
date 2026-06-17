namespace NyautomatorUI.Server.Automation;

public class ObsGetRecordDirectory : ObsRequestReactionBase
{
    public override string Id => "OBS.GetRecordDirectory";
    public override string DisplayName => "OBS: Get Record Directory";
    public override string Description => "Gets current record output directory.";
    public override string RequestName => "GetRecordDirectory";

    protected override object? BuildRequestData() => null;
}
