namespace NyautomatorUI.Server.Automation;

public class ObsGetSpecialInputs : ObsRequestReactionBase
{
    public override string Id => "OBS.GetSpecialInputs";
    public override string DisplayName => "OBS: Get Special Inputs";
    public override string Description => "Gets the names of all special inputs.";
    public override string RequestName => "GetSpecialInputs";
    protected override object? BuildRequestData() => null;
}
