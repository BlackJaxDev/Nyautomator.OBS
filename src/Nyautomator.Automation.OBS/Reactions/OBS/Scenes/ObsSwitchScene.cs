namespace NyautomatorUI.Server.Automation;

using System.Threading.Tasks;

public class ObsSwitchScene : ObsReactionBase
{
    public override string Id => "OBS.SwitchScene";
    public override string DisplayName => "OBS: Switch Scene";
    public override string Description => "Switches the current program scene in OBS.";

    public string SceneName { get; set; } = string.Empty;

    public override async Task ExecuteAsync()
    {
        if (string.IsNullOrWhiteSpace(SceneName))
            return;

        foreach (var obs in EnumerateTargets())
        {
            try { await obs.SetCurrentProgramSceneAsync(SceneName); } catch { }
        }
    }
}
