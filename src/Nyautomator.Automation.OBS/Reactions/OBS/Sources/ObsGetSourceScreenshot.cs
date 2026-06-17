namespace NyautomatorUI.Server.Automation;

public class ObsGetSourceScreenshot : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSourceScreenshot";
    public override string DisplayName => "OBS: Get Source Screenshot";
    public override string Description => "Gets a Base64-encoded screenshot of a source.";
    public override string RequestName => "GetSourceScreenshot";

    public string? SourceName { get; set; }
    public string? SourceUuid { get; set; }
    public string ImageFormat { get; set; } = string.Empty;
    public int? ImageWidth { get; set; }
    public int? ImageHeight { get; set; }
    public int? ImageCompressionQuality { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("sourceName", SourceName),
        ("sourceUuid", SourceUuid),
        ("imageFormat", ImageFormat),
        ("imageWidth", ImageWidth),
        ("imageHeight", ImageHeight),
        ("imageCompressionQuality", ImageCompressionQuality)
    );
}
