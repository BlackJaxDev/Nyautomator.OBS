namespace NyautomatorUI.Server.Automation;

public class ObsBroadcastCustomEvent : ObsRequestReactionBase
{
    public override string Id => "OBS.BroadcastCustomEvent";
    public override string DisplayName => "OBS: Broadcast Custom Event";
    public override string Description => "Broadcasts a CustomEvent to all WebSocket clients.";
    public override string RequestName => "BroadcastCustomEvent";

    // JSON for the data payload to emit to all receivers
    public string? EventData { get; set; } = "";

    protected override object? BuildRequestData()
        => Dict(("eventData", ParseJson(EventData) ?? new System.Collections.Generic.Dictionary<string, object?>()));
}
