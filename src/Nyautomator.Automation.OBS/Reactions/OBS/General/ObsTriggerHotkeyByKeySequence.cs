namespace NyautomatorUI.Server.Automation;

public class ObsTriggerHotkeyByKeySequence : ObsRequestReactionBase
{
    public override string Id => "OBS.TriggerHotkeyByKeySequence";
    public override string DisplayName => "OBS: Trigger Hotkey By Key Sequence";
    public override string Description => "Triggers a hotkey using a sequence of keys.";
    public override string RequestName => "TriggerHotkeyByKeySequence";

    public string? KeyId { get; set; } = null;
    public bool? Shift { get; set; } = null;
    public bool? Control { get; set; } = null;
    public bool? Alt { get; set; } = null;
    public bool? Command { get; set; } = null;

    protected override object? BuildRequestData()
    {
        System.Collections.Generic.Dictionary<string, object?>? modifiers = null;
        if ((Shift ?? false) || (Control ?? false) || (Alt ?? false) || (Command ?? false))
        {
            modifiers = Dict(
                ("shift", Shift == true),
                ("control", Control == true),
                ("alt", Alt == true),
                ("command", Command == true)
            );
        }
        return Dict(("keyId", KeyId), ("keyModifiers", modifiers));
    }
}
