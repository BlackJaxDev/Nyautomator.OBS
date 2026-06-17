using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Nyautomator.OBS;
using Newtonsoft.Json.Linq;

namespace NyautomatorUI.Server.Automation;

internal static class ObsValueNodeHelper
{
    public static OBSInterface? ResolveConnection(string? obsUrl)
    {
        if (!string.IsNullOrWhiteSpace(obsUrl))
        {
            var target = NormalizeUrl(obsUrl);
            return OBSInterface.ActiveOBSConnections.FirstOrDefault(x => NormalizeUrl(x.ServerUrl) == target);
        }

        return OBSInterface.ActiveOBSConnections.FirstOrDefault();
    }

    public static string NormalizeHandle(string? handle)
    {
        var normalized = AutomationValueHelper.NormalizeValueHandle(handle);
        return string.IsNullOrEmpty(normalized) ? string.Empty : normalized.ToLowerInvariant();
    }

    public static string NormalizeUrl(string? url)
        => (url ?? string.Empty).Trim().TrimEnd('/').ToLowerInvariant();

    public static string? GetStringField(object? data, string name)
    {
        if (data is null || string.IsNullOrWhiteSpace(name))
            return null;

        if (data is IDictionary dict)
        {
            foreach (DictionaryEntry entry in dict)
            {
                if (entry.Key is string sk && string.Equals(sk, name, StringComparison.OrdinalIgnoreCase))
                    return entry.Value?.ToString();
            }
        }

        if (data is JObject jobj)
        {
            var token = jobj[name];
            if (token != null)
                return token.Type == JTokenType.Null || token.Type == JTokenType.Undefined ? null : token.ToString();
        }

        if (data is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.Object && je.TryGetProperty(name, out var prop))
            {
                return prop.ValueKind switch
                {
                    JsonValueKind.Null or JsonValueKind.Undefined => null,
                    JsonValueKind.String => prop.GetString(),
                    JsonValueKind.Number => prop.ToString(),
                    JsonValueKind.True => bool.TrueString,
                    JsonValueKind.False => bool.FalseString,
                    _ => prop.ToString()
                };
            }
        }

        var type = data.GetType();
        var property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (property != null)
        {
            var value = property.GetValue(data);
            return value?.ToString();
        }

        var field = type.GetField(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (field != null)
        {
            var value = field.GetValue(data);
            return value?.ToString();
        }

        return null;
    }

    public static bool? GetBoolField(object? data, string name)
    {
        var value = GetField(data, name);
        if (value is null)
            return null;

        if (value is bool b)
            return b;
        if (value is string s && bool.TryParse(s, out var parsedBool))
            return parsedBool;
        if (value is int i)
            return i != 0;
        if (value is long l)
            return l != 0;
        if (value is double d)
            return Math.Abs(d) > double.Epsilon;
        if (value is JsonElement je)
        {
            return je.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Number when je.TryGetInt64(out var jl) => jl != 0,
                JsonValueKind.String when bool.TryParse(je.GetString(), out var js) => js,
                _ => null
            };
        }
        if (value is JToken jt)
        {
            if (jt.Type == JTokenType.Boolean)
                return jt.Value<bool>();
            if (jt.Type == JTokenType.Integer)
                return jt.Value<long>() != 0;
            if (jt.Type == JTokenType.String && bool.TryParse(jt.ToString(), out var parsed))
                return parsed;
        }

        return null;
    }

    public static int? GetIntField(object? data, string name)
    {
        var value = GetField(data, name);
        if (value is null)
            return null;

        if (value is int i)
            return i;
        if (value is long l)
            return unchecked((int)l);
        if (value is double d)
            return (int)d;
        if (value is decimal m)
            return (int)m;
        if (value is string s && int.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedInt))
            return parsedInt;
        if (value is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.Number && je.TryGetInt32(out var ji))
                return ji;
            if (je.ValueKind == JsonValueKind.String && int.TryParse(je.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var js))
                return js;
        }
        if (value is JToken jt)
        {
            if (jt.Type == JTokenType.Integer)
                return jt.Value<int>();
            if (jt.Type == JTokenType.Float)
                return (int)jt.Value<double>();
            if (jt.Type == JTokenType.String && int.TryParse(jt.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
                return parsed;
        }

        return null;
    }

    private static object? GetField(object? data, string name)
    {
        if (data is null || string.IsNullOrWhiteSpace(name))
            return null;

        if (data is IDictionary dict)
        {
            foreach (DictionaryEntry entry in dict)
            {
                if (entry.Key is string sk && string.Equals(sk, name, StringComparison.OrdinalIgnoreCase))
                    return entry.Value;
            }
        }

        if (data is JObject jobj && jobj.TryGetValue(name, StringComparison.OrdinalIgnoreCase, out var token))
            return token;

        if (data is JsonElement je && je.ValueKind == JsonValueKind.Object && je.TryGetProperty(name, out var prop))
            return prop;

        var type = data.GetType();
        var property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (property != null)
            return property.GetValue(data);

        var field = type.GetField(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (field != null)
            return field.GetValue(data);

        return null;
    }

    public static object? ClonePayload(object? payload)
    {
        switch (payload)
        {
            case null:
                return null;
            case JsonElement element:
                return element.Clone();
            case byte[] buffer:
                return (byte[])buffer.Clone();
            case ReadOnlyMemory<byte> rom:
                return rom.ToArray();
            case JToken token:
                return token.DeepClone();
            default:
                return payload;
        }
    }
}
