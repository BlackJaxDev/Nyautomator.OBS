namespace NyautomatorUI.Server.Automation;

public class ObsGetCurrentSceneTransitionCursor : ObsRequestReactionBase
{
    public override string Id => "OBS.GetCurrentSceneTransitionCursor";
    public override string DisplayName => "OBS: Get Current Scene Transition Cursor";
    public override string Description => "Gets the cursor position of the current scene transition.";
    public override string RequestName => "GetCurrentSceneTransitionCursor";

    protected override object? BuildRequestData() => null;
}
