namespace NyautomatorUI.Server.Automation;

public class ObsGetHotkeyList : ObsRequestReactionBase
{
    public override string Id => "OBS.GetHotkeyList";
    public override string DisplayName => "OBS: Get Hotkey List";
    public override string Description => "Gets all hotkey names in OBS.";
    public override string RequestName => "GetHotkeyList";
    protected override object? BuildRequestData() => null; // no request fields
}
