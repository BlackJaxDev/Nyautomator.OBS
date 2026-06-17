namespace Nyautomator.OBS;

public sealed class OBSConnection
{
    public string? Url { get; set; }
    public string? Pass { get; set; }
    public bool? UseMsgPack { get; set; } = false;
}
