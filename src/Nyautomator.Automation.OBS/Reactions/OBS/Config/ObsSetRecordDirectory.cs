namespace NyautomatorUI.Server.Automation;

public class ObsSetRecordDirectory : ObsRequestReactionBase
{
    public override string Id => "OBS.SetRecordDirectory";
    public override string DisplayName => "OBS: Set Record Directory";
    public override string Description => "Sets current record output directory.";
    public override string RequestName => "SetRecordDirectory";

    public string RecordDirectory { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("recordDirectory", RecordDirectory));
}
