namespace NyautomatorUI.Server.Automation;

public class ObsTriggerStudioModeTransition : ObsRequestReactionBase
{
    public override string Id => "OBS.TriggerStudioModeTransition";
    public override string DisplayName => "OBS: Trigger Studio Mode Transition";
    public override string Description => "Triggers the current scene transition (studio mode).";
    public override string RequestName => "TriggerStudioModeTransition";

    protected override object? BuildRequestData() => null;
}
