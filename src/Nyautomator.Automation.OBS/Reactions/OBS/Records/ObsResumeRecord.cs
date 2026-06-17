namespace NyautomatorUI.Server.Automation;

public class ObsResumeRecord : ObsRequestReactionBase
{
    public override string Id => "OBS.ResumeRecord";
    public override string DisplayName => "OBS: Resume Record";
    public override string Description => "Resumes the record output.";
    public override string RequestName => "ResumeRecord";

    protected override object? BuildRequestData() => null;
}
