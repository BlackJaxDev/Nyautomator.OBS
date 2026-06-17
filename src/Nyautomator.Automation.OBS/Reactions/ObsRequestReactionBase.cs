namespace NyautomatorUI.Server.Automation;

using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

// Base class for OBS WebSocket request reactions that send a raw request with optional JSON payload.
public abstract class ObsRequestReactionBase : ObsReactionBase
{
    // The OBS request name, e.g., "GetVersion", "SetCurrentProgramScene"
    public abstract string RequestName { get; }

    // Optional JSON object containing request data, for example: { "sceneName": "My Scene" }
    public string? RequestData { get; set; }

    public override async Task ExecuteAsync()
    {
        var payload = BuildRequestData();
        foreach (var obs in EnumerateTargets())
        {
            try { await obs.SendRequestAsync(RequestName, payload); } catch { }
        }
    }

    // Allow derived classes to build request payloads from typed properties
    protected virtual object? BuildRequestData() => ParseJson(RequestData);

    protected static object? ParseJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            using var doc = JsonDocument.Parse(json);
            return FromElement(doc.RootElement);
        }
        catch
        {
            return null;
        }
    }

    protected static Dictionary<string, object?> Dict(params (string key, object? value)[] pairs)
    {
        var d = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (var (k, v) in pairs)
        {
            if (v is null) continue; // omit nulls
            d[k] = v;
        }
        return d;
    }

    protected static object? FromElement(JsonElement el)
    {
        switch (el.ValueKind)
        {
            case JsonValueKind.Object:
                var dict = new Dictionary<string, object?>();
                foreach (var prop in el.EnumerateObject())
                    dict[prop.Name] = FromElement(prop.Value);
                return dict;
            case JsonValueKind.Array:
                var list = new List<object?>();
                foreach (var item in el.EnumerateArray())
                    list.Add(FromElement(item));
                return list;
            case JsonValueKind.String:
                return el.GetString();
            case JsonValueKind.Number:
                if (el.TryGetInt64(out var l)) return l;
                if (el.TryGetDouble(out var d)) return d;
                return null;
            case JsonValueKind.True: return true;
            case JsonValueKind.False: return false;
            case JsonValueKind.Null:
            case JsonValueKind.Undefined:
            default:
                return null;
        }
    }
}
