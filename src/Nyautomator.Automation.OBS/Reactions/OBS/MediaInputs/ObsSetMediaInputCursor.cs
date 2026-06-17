namespace NyautomatorUI.Server.Automation;

public class ObsSetMediaInputCursor : ObsRequestReactionBase
{
    public override string Id => "OBS.SetMediaInputCursor";
    public override string DisplayName => "OBS: Set Media Input Cursor";
    public override string Description => "Sets the cursor position of a media input.";
    public override string RequestName => "SetMediaInputCursor";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public int MediaCursor { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("mediaCursor", MediaCursor));
}
