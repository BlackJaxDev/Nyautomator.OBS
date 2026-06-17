namespace NyautomatorUI.Server.Automation;

using System.Threading.Tasks;

// ===== Reactions (Outputs) =====
public class ObsToggleSource : ObsReactionBase
{
    public override string Id => "OBS.ToggleSource";
    public override string DisplayName => "OBS: Toggle Source";
    public override string Description => "Toggles the visibility of a source within a scene in OBS.";

    public string SceneName { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;

    public override async Task ExecuteAsync()
    {
        if (string.IsNullOrWhiteSpace(SceneName) ||
            string.IsNullOrWhiteSpace(SourceName))
            return;

        // Best-effort: toggle on selected OBS connections
        foreach (var obs in EnumerateTargets())
        {
            try
            {
                var idResp = await obs.GetSceneItemIdAsync(SceneName, SourceName);
                if (idResp?.RequestStatus?.Result != true)
                    continue;

                var sid = GetIntField(idResp.ResponseData, "sceneItemId");
                if (sid is null)
                    continue;

                var enabledResp = await obs.GetSceneItemEnabledAsync(SceneName, sid.Value);
                var currentlyEnabled = GetBoolField(enabledResp?.ResponseData, "sceneItemEnabled") ?? false;
                await obs.SetSceneItemEnabledAsync(SceneName, sid.Value, !currentlyEnabled);
            }
            catch { }
        }
    }
}
