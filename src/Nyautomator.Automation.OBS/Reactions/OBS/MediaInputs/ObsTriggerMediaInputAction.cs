namespace NyautomatorUI.Server.Automation;

public class ObsTriggerMediaInputAction : ObsRequestReactionBase
{
    public override string Id => "OBS.TriggerMediaInputAction";
    public override string DisplayName => "OBS: Trigger Media Input Action";
    public override string Description => "Triggers an action on a media input.";
    public override string RequestName => "TriggerMediaInputAction";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string MediaAction { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("inputName", InputName), ("inputUuid", InputUuid), ("mediaAction", MediaAction));
}
