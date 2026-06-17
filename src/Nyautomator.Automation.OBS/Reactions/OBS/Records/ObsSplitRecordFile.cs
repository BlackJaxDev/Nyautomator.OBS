namespace NyautomatorUI.Server.Automation;

public class ObsSplitRecordFile : ObsRequestReactionBase
{
    public override string Id => "OBS.SplitRecordFile";
    public override string DisplayName => "OBS: Split Record File";
    public override string Description => "Splits the current file being recorded into a new file.";
    public override string RequestName => "SplitRecordFile";

    protected override object? BuildRequestData() => null;
}
