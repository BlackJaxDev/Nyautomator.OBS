namespace NyautomatorUI.Server.Automation;

public sealed class ObsStudioModeStateChanged : ObsEventAction
{
    public override string EventType => "StudioModeStateChanged";
    protected override string FriendlyName => "Studio Mode State Changed";
    public override string Description => "Studio mode has been enabled or disabled.";
    public override string Id => $"OBS.UI.{EventType}";
}
