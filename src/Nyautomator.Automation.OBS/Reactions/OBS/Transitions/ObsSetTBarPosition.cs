namespace NyautomatorUI.Server.Automation;

public class ObsSetTBarPosition : ObsRequestReactionBase
{
    public override string Id => "OBS.SetTBarPosition";
    public override string DisplayName => "OBS: Set T-Bar Position";
    public override string Description => "Sets the position of the TBar.";
    public override string RequestName => "SetTBarPosition";

    public double Position { get; set; }
    public bool? Release { get; set; }

    protected override object? BuildRequestData() => Dict(("position", Position), ("release", Release));
}
