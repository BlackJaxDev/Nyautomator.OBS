namespace NyautomatorUI.Server.Automation;

public class ObsPauseRecord : ObsRequestReactionBase
{
    public override string Id => "OBS.PauseRecord";
    public override string DisplayName => "OBS: Pause Record";
    public override string Description => "Pauses the record output.";
    public override string RequestName => "PauseRecord";

    protected override object? BuildRequestData() => null;
}
