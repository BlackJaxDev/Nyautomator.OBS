using Nyautomator;
namespace NyautomatorUI.Server.Automation;

using Nyautomator.OBS;
using System.Collections;
using System.Threading.Tasks;

// Base class for OBS reactions with optional per-connection targeting
public abstract class ObsReactionBase : ReactionType, IAsyncReaction
{
    // Optional: when set, targets only the OBS connection whose URL matches (case-insensitive, ignoring trailing slash)
    [OptionsProvider(typeof(ObsUrlOptionsProvider))]
    public string? ObsUrl { get; set; }

    public sealed override void Execute()
        => ExecuteAsync().GetAwaiter().GetResult();

    public virtual Task ExecuteAsync()
        => Task.CompletedTask;

    protected IEnumerable<OBSInterface> EnumerateTargets()
    {
        if (!string.IsNullOrWhiteSpace(ObsUrl))
        {
            var target = Normalize(ObsUrl);
            var match = OBSInterface.ActiveOBSConnections.FirstOrDefault(x => Normalize(x.ServerUrl) == target);
            if (match != null)
                yield return match;
            yield break;
        }

        foreach (var obs in OBSInterface.ActiveOBSConnections)
            yield return obs;
    }

    private static string Normalize(string? url)
        => (url ?? string.Empty).Trim().TrimEnd('/').ToLowerInvariant();

    protected static int? GetIntField(object? data, string name)
    {
        if (data is null) return null;

        // Dictionary<string, object>
        if (data is IDictionary dict)
        {
            foreach (DictionaryEntry de in dict)
            {
                if (de.Key is string sk && string.Equals(sk, name, StringComparison.OrdinalIgnoreCase))
                {
                    var v = de.Value;
                    if (v is int i) return i;
                    if (v is long l) return unchecked((int)l);
                    if (v is double d) return (int)d;
                    if (v is decimal m) return (int)m;
                    if (v is string s && int.TryParse(s, out var si)) return si;
                }
            }
        }

        // Newtonsoft JObject
        if (data is Newtonsoft.Json.Linq.JObject jobj)
        {
            var tok = jobj[name];
            if (tok != null)
            {
                if (tok.Type == Newtonsoft.Json.Linq.JTokenType.Integer && tok.ToObject<long?>() is long l)
                    return unchecked((int)l);
                if (tok.Type == Newtonsoft.Json.Linq.JTokenType.Float && tok.ToObject<double?>() is double d)
                    return (int)d;
                if (tok.Type == Newtonsoft.Json.Linq.JTokenType.String && int.TryParse(tok.ToString(), out var si))
                    return si;
            }
        }

        // System.Text.Json
        if (data is System.Text.Json.JsonElement je)
        {
            if (je.ValueKind == System.Text.Json.JsonValueKind.Object && je.TryGetProperty(name, out var el))
            {
                if (el.ValueKind == System.Text.Json.JsonValueKind.Number && el.TryGetInt32(out var i)) return i;
                if (el.ValueKind == System.Text.Json.JsonValueKind.String && int.TryParse(el.GetString(), out var si)) return si;
            }
        }

        return null;
    }

    protected static bool? GetBoolField(object? data, string name)
    {
        if (data is null) return null;

        if (data is IDictionary dict)
        {
            foreach (DictionaryEntry de in dict)
            {
                if (de.Key is string sk && string.Equals(sk, name, StringComparison.OrdinalIgnoreCase))
                {
                    var v = de.Value;
                    if (v is bool b) return b;
                    if (v is string s && bool.TryParse(s, out var sb)) return sb;
                    if (v is int i) return i != 0;
                    if (v is long l) return l != 0;
                }
            }
        }

        if (data is Newtonsoft.Json.Linq.JObject jobj)
        {
            var tok = jobj[name];
            if (tok != null)
            {
                if (tok.Type == Newtonsoft.Json.Linq.JTokenType.Boolean && tok.ToObject<bool?>() is bool b)
                    return b;
                if (tok.Type == Newtonsoft.Json.Linq.JTokenType.Integer && tok.ToObject<long?>() is long l)
                    return l != 0;
                if (tok.Type == Newtonsoft.Json.Linq.JTokenType.String && bool.TryParse(tok.ToString(), out var sb))
                    return sb;
            }
        }

        if (data is System.Text.Json.JsonElement je)
        {
            if (je.ValueKind == System.Text.Json.JsonValueKind.Object && je.TryGetProperty(name, out var el))
            {
                if (el.ValueKind == System.Text.Json.JsonValueKind.True) return true;
                if (el.ValueKind == System.Text.Json.JsonValueKind.False) return false;
                if (el.ValueKind == System.Text.Json.JsonValueKind.Number && el.TryGetInt32(out var i)) return i != 0;
                if (el.ValueKind == System.Text.Json.JsonValueKind.String && bool.TryParse(el.GetString(), out var sb)) return sb;
            }
        }

        return null;
    }
}