namespace NyautomatorUI.Server.Automation;

public class ObsOffsetMediaInputCursor : ObsRequestReactionBase
{
    public override string Id => "OBS.OffsetMediaInputCursor";
    public override string DisplayName => "OBS: Offset Media Input Cursor";
    public override string Description => "Offsets the current cursor position of a media input by the specified value.";
    public override string RequestName => "OffsetMediaInputCursor";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public int MediaCursorOffset { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("mediaCursorOffset", MediaCursorOffset));
}
