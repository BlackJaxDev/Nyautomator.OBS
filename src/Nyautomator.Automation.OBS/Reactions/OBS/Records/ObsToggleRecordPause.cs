namespace NyautomatorUI.Server.Automation;

public class ObsToggleRecordPause : ObsRequestReactionBase
{
    public override string Id => "OBS.ToggleRecordPause";
    public override string DisplayName => "OBS: Toggle Record Pause";
    public override string Description => "Toggles pause on the record output.";
    public override string RequestName => "ToggleRecordPause";

    protected override object? BuildRequestData() => null;
}
