namespace NyautomatorUI.Server.Automation;

public class ObsGetInputDefaultSettings : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputDefaultSettings";
    public override string DisplayName => "OBS: Get Input Default Settings";
    public override string Description => "Gets the default settings for an input kind.";
    public override string RequestName => "GetInputDefaultSettings";

    public string InputKind { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("inputKind", InputKind));
}
