namespace NyautomatorUI.Server.Automation;

public class ObsTriggerHotkeyByName : ObsRequestReactionBase
{
    public override string Id => "OBS.TriggerHotkeyByName";
    public override string DisplayName => "OBS: Trigger Hotkey By Name";
    public override string Description => "Triggers a hotkey using its name.";
    public override string RequestName => "TriggerHotkeyByName";

    public string HotkeyName { get; set; } = string.Empty;
    public string? ContextName { get; set; } = null;

    protected override object? BuildRequestData()
        => Dict(("hotkeyName", HotkeyName), ("contextName", ContextName));
}
