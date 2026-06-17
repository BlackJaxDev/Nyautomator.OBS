namespace NyautomatorUI.Server.Automation;

public class ObsSendStreamCaption : ObsRequestReactionBase
{
    public override string Id => "OBS.SendStreamCaption";
    public override string DisplayName => "OBS: Send Stream Caption";
    public override string Description => "Sends CEA-608 caption text over the stream output.";
    public override string RequestName => "SendStreamCaption";

    public string CaptionText { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("captionText", CaptionText));
}
