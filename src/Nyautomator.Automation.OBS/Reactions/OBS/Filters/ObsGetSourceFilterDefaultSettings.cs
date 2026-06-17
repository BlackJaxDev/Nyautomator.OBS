namespace NyautomatorUI.Server.Automation;

public class ObsGetSourceFilterDefaultSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSourceFilterDefaultSettings";
    public override string DisplayName => "OBS: Get Source Filter Default Settings";
    public override string Description => "Gets the default settings for a filter kind.";
    public override string RequestName => "GetSourceFilterDefaultSettings";

    public string FilterKind { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("filterKind", FilterKind));
}
