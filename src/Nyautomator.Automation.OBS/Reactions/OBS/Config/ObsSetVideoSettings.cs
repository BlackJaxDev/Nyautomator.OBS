namespace NyautomatorUI.Server.Automation;

public class ObsSetVideoSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.SetVideoSettings";
    public override string DisplayName => "OBS: Set Video Settings";
    public override string Description => "Sets current video settings. Fields must be specified in pairs.";
    public override string RequestName => "SetVideoSettings";

    public int? FpsNumerator { get; set; }
    public int? FpsDenominator { get; set; }
    public int? BaseWidth { get; set; }
    public int? BaseHeight { get; set; }
    public int? OutputWidth { get; set; }
    public int? OutputHeight { get; set; }

    protected override object? BuildRequestData() => Dict(
        ("fpsNumerator", FpsNumerator),
        ("fpsDenominator", FpsDenominator),
        ("baseWidth", BaseWidth),
        ("baseHeight", BaseHeight),
        ("outputWidth", OutputWidth),
        ("outputHeight", OutputHeight)
    );
}
