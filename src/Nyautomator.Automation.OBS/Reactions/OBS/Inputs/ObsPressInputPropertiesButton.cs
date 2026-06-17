namespace NyautomatorUI.Server.Automation;

public class ObsPressInputPropertiesButton : ObsRequestReactionBase
{
    public override string Id => "OBS.PressInputPropertiesButton";
    public override string DisplayName => "OBS: Press Input Properties Button";
    public override string Description => "Presses a button in the properties of an input.";
    public override string RequestName => "PressInputPropertiesButton";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string PropertyName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(
        ("inputName", InputName),
        ("inputUuid", InputUuid),
        ("propertyName", PropertyName)
    );
}
