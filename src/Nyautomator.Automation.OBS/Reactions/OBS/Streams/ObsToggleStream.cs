namespace NyautomatorUI.Server.Automation;

public class ObsToggleStream : ObsRequestReactionBase
{
    public override string Id => "OBS.ToggleStream";
    public override string DisplayName => "OBS: Toggle Stream";
    public override string Description => "Toggles the status of the stream output.";
    public override string RequestName => "ToggleStream";

    protected override object? BuildRequestData() => null;
}
