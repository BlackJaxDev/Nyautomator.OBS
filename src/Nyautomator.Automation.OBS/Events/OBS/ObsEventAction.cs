using Nyautomator;
using Nyautomator.OBS;
using Nyautomator.OBS.Events;

namespace NyautomatorUI.Server.Automation;

// Base class for specific OBS WebSocket events as action nodes
public abstract class ObsEventAction : ActionType
{
    // Matches the OBSEventType enum name from Nyautomator.OBS.Events
    public abstract string EventType { get; }
    protected abstract string FriendlyName { get; }

    // Default (legacy) fallback. Concrete events will override to provide Minor segment explicitly.
    public override string Id => $"OBS.Event.{EventType}";
    public override string DisplayName => $"OBS: {FriendlyName}";

    // Advertise value output type so ObjectProperty nodes can explore OBS event data
    public override Type? GetOutputType(string? outputHandle)
    {
        if (!Enum.TryParse<OBSEventType>(EventType, ignoreCase: true, out var evt))
            return null;
        if (!OBSEventManager.EventDataDictionary.TryGetValue(evt, out var t) || t == null)
            return null;
        return ResolveOutputTypeToken($"object:{t.FullName}", fallbackToObject: false);
    }
}
