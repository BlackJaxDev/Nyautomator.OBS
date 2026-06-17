namespace NyautomatorUI.Server.Automation;

public sealed class ObsScreenshotSaved : ObsEventAction
{
    public override string EventType => "ScreenshotSaved";
    protected override string FriendlyName => "Screenshot Saved";
    public override string Description => "A screenshot has been saved (Hotkeys Screenshot Output).";
    public override string Id => $"OBS.UI.{EventType}";
}
