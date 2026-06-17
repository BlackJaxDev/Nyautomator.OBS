namespace NyautomatorUI.Server.Automation;

public class ObsCreateRecordChapter : ObsRequestReactionBase
{
    public override string Id => "OBS.CreateRecordChapter";
    public override string DisplayName => "OBS: Create Record Chapter";
    public override string Description => "Adds a new chapter marker to the file currently being recorded.";
    public override string RequestName => "CreateRecordChapter";

    public string? ChapterName { get; set; }

    protected override object? BuildRequestData() => Dict(("chapterName", ChapterName));
}
