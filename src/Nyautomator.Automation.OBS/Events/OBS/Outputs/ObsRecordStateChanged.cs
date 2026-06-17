namespace NyautomatorUI.Server.Automation;

public sealed class ObsRecordStateChanged : ObsEventAction
{
    public override string EventType => "RecordStateChanged";
    protected override string FriendlyName => "Record State Changed";
    public override string Description => "The state of the record output has changed.";
    public override string Id => $"OBS.Outputs.{EventType}";
}
