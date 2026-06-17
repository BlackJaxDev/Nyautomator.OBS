namespace NyautomatorUI.Server.Automation;

public class ObsToggleRecord : ObsRequestReactionBase
{
    public override string Id => "OBS.ToggleRecord";
    public override string DisplayName => "OBS: Toggle Record";
    public override string Description => "Toggles the status of the record output.";
    public override string RequestName => "ToggleRecord";

    protected override object? BuildRequestData() => null;
}
