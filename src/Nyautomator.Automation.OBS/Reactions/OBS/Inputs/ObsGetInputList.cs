namespace NyautomatorUI.Server.Automation;

public class ObsGetInputList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputList";
    public override string DisplayName => "OBS: Get Input List";
    public override string Description => "Gets an array of all inputs in OBS.";
    public override string RequestName => "GetInputList";

    public string? InputKind { get; set; }

    protected override object? BuildRequestData() => Dict(("inputKind", InputKind));
}
