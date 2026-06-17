namespace NyautomatorUI.Server.Automation;

public class ObsGetInputPropertiesListPropertyItems : ObsRequestReactionBase
{
    public override string Id => "OBS.GetInputPropertiesListPropertyItems";
    public override string DisplayName => "OBS: Get Input Properties List Property Items";
    public override string Description => "Gets the items of a list property from an input's properties.";
    public override string RequestName => "GetInputPropertiesListPropertyItems";

    public string? InputName { get; set; }
    public string? InputUuid { get; set; }
    public string PropertyName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(
        ("inputName", InputName),
        ("inputUuid", InputUuid),
        ("propertyName", PropertyName)
    );
}
