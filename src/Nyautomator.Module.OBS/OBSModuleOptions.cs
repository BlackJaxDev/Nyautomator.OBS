using Nyautomator.OBS;

namespace Nyautomator.Modules.OBS;

public sealed class OBSModuleOptions
{
    public List<OBSConnection> Connections { get; set; } = [];

    public bool AutoDiscovery { get; set; } = true;

    public static OBSModuleOptions CreateDefault() => new();
}
