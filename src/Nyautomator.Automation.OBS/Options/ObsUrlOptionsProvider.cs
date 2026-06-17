using Nyautomator;
namespace NyautomatorUI.Server.Automation;

// Dynamic OBS URL list provider
public sealed class ObsUrlOptionsProvider : IStringOptionsProvider
{
    public IEnumerable<string> GetOptions()
    {
        foreach (var o in Nyautomator.OBS.OBSInterface.ActiveOBSConnections)
            if (!string.IsNullOrWhiteSpace(o.ServerUrl))
                yield return Normalize(o.ServerUrl);
    }

    private static string Normalize(string? url)
        => (url ?? string.Empty).Trim().TrimEnd('/').ToLowerInvariant();
}
