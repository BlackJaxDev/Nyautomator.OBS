using System.Collections.Concurrent;
using Nyautomator.OBS;
using Nyautomator.OBS.Events;

namespace NyautomatorUI.Server.Automation;

/// <summary>
/// Registers OBS WebSocket events as an automation event source.
/// </summary>
public static class OBSAutomationIntegration
{
    private const string SourceName = "OBS";

    private static readonly ConcurrentDictionary<string, string> EventTypeIdByName = new(StringComparer.OrdinalIgnoreCase);
    private static bool _registered;
    private static bool _wired;

    public static void Register()
    {
        if (_registered)
            return;

        AutomationFlowEngine.RegisterExternalEventSource(SourceName, Link, Unlink);
        _registered = true;
    }

    private static void Link()
    {
        if (_wired)
            return;

        foreach (var obs in OBSInterface.ActiveOBSConnections)
        {
            try { obs.EventManager.EventReceived += OnEventReceived; } catch { }
        }

        OBSInterface.ConnectionAdded += OnConnectionAdded;
        OBSInterface.ConnectionRemoved += OnConnectionRemoved;
        _wired = true;
    }

    private static void Unlink()
    {
        if (!_wired)
            return;

        foreach (var obs in OBSInterface.ActiveOBSConnections)
        {
            try { obs.EventManager.EventReceived -= OnEventReceived; } catch { }
        }

        OBSInterface.ConnectionAdded -= OnConnectionAdded;
        OBSInterface.ConnectionRemoved -= OnConnectionRemoved;
        EventTypeIdByName.Clear();
        _wired = false;
    }

    private static void OnConnectionAdded(OBSInterface obs)
    {
        try { obs.EventManager.EventReceived += OnEventReceived; } catch { }
    }

    private static void OnConnectionRemoved(OBSInterface obs)
    {
        try { obs.EventManager.EventReceived -= OnEventReceived; } catch { }
    }

    private static void OnEventReceived(OBSEventType eventType, object? eventData)
    {
        var triggerType = ResolveActionTypeId(eventType);
        if (string.IsNullOrWhiteSpace(triggerType))
            return;

        AutomationFlowEngine.DispatchExternalAction(SourceName, triggerType, eventData);
    }

    private static string ResolveActionTypeId(OBSEventType eventType)
    {
        var eventName = eventType.ToString();
        if (EventTypeIdByName.TryGetValue(eventName, out var typeId))
            return typeId;

        var match = AutomationTypeCatalog.Types
            .Where(static type => type.Kind.Equals(AutomationKind.Action.ToString(), StringComparison.InvariantCultureIgnoreCase))
            .Select(static type => AutomationEngine.CreateInstance(type.Id, null))
            .OfType<ObsEventAction>()
            .FirstOrDefault(action => string.Equals(action.EventType, eventName, StringComparison.OrdinalIgnoreCase));

        if (match is null)
            return string.Empty;

        EventTypeIdByName[eventName] = match.Id;
        return match.Id;
    }
}
