namespace NyautomatorUI.Server.Automation;

public sealed class ObsMediaInputActionTriggered : ObsEventAction
{
    public override string EventType => "MediaInputActionTriggered";
    protected override string FriendlyName => "Media Input Action Triggered";
    public override string Description => "An action has been performed on an input.";
    public override string Id => $"OBS.MediaInputs.{EventType}";
}
