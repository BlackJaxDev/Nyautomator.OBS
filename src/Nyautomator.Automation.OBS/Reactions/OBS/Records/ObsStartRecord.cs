namespace NyautomatorUI.Server.Automation;

public class ObsStartRecord : ObsRequestReactionBase
{
    public override string Id => "OBS.StartRecord";
    public override string DisplayName => "OBS: Start Record";
    public override string Description => "Starts the record output.";
    public override string RequestName => "StartRecord";

    protected override object? BuildRequestData() => null;
}
