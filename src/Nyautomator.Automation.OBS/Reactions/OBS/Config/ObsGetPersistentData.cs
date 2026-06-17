namespace NyautomatorUI.Server.Automation;

public class ObsGetPersistentData : ObsRequestReactionBase
{
    public override string Id => "OBS.GetPersistentData";
    public override string DisplayName => "OBS: Get Persistent Data";
    public override string Description => "Gets the value of a slot from the selected data realm.";
    public override string RequestName => "GetPersistentData";

    // OBS_WEBSOCKET_DATA_REALM_GLOBAL or OBS_WEBSOCKET_DATA_REALM_PROFILE
    public string Realm { get; set; } = string.Empty;
    public string SlotName { get; set; } = string.Empty;

    protected override object? BuildRequestData() => Dict(("realm", Realm), ("slotName", SlotName));
}
