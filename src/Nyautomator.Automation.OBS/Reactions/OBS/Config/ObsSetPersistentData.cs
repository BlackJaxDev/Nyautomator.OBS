namespace NyautomatorUI.Server.Automation;

public class ObsSetPersistentData : ObsRequestReactionBase
{
    public override string Id => "OBS.SetPersistentData";
    public override string DisplayName => "OBS: Set Persistent Data";
    public override string Description => "Sets the value of a slot in the selected data realm.";
    public override string RequestName => "SetPersistentData";

    public string Realm { get; set; } = string.Empty; // OBS_WEBSOCKET_DATA_REALM_GLOBAL or OBS_WEBSOCKET_DATA_REALM_PROFILE
    public string SlotName { get; set; } = string.Empty;
    // Arbitrary JSON value for slotValue
    public string? SlotValueJson { get; set; } = "";

    protected override object? BuildRequestData() => Dict(("realm", Realm), ("slotName", SlotName), ("slotValue", ParseJson(SlotValueJson)));
}
