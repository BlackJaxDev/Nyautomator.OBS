namespace NyautomatorUI.Server.Automation;

public class ObsGetMediaInputStatus : ObsRequestReactionBase
{
    public override string Id => "OBS.GetMediaInputStatus";
    public override string DisplayName => "OBS: Get Media Input Status";
    public override string Description => "Gets the status of a media input.";
    public override string RequestName => "GetMediaInputStatus";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid));
}
