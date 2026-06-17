namespace NyautomatorUI.Server.Automation;

public class ObsSaveSourceScreenshot : ObsRequestReactionBase
{
    public override string Id => "OBS.SaveSourceScreenshot";
    public override string DisplayName => "OBS: Save Source Screenshot";
    public override string Description => "Saves a screenshot of a source to the filesystem.";
    public override string RequestName => "SaveSourceScreenshot";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string ImageFormat { get; set; } = string.Empty;
    public string ImageFilePath { get; set; } = string.Empty;
    public int? ImageWidth { get; set; }
    public int? ImageHeight { get; set; }
    public int? ImageCompressionQuality { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("imageFormat", ImageFormat),
        ("imageFilePath", ImageFilePath),
        ("imageWidth", ImageWidth),
        ("imageHeight", ImageHeight),
        ("imageCompressionQuality", ImageCompressionQuality)
    );
}
