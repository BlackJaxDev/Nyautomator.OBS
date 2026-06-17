namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        [Flags]
        public enum EventSubscription
        {
            None = 0,
            General = 0x1,
            Config = 0x2,
            Scenes = 0x4,
            Inputs = 0x8,
            Transitions = 0x10,
            Filters = 0x20,
            Outputs = 0x40,
            SceneItems = 0x80,
            MediaInputs = 0x100,
            Vendors = 0x200,
            Ui = 0x400,
            All = General | Config | Scenes | Inputs | Transitions | Filters | Outputs | SceneItems | MediaInputs | Vendors | Ui,
            InputVolumeMeters = 0x400000,
            InputActiveStateChanged = 0x800000,
            InputShowStateChanged = 0x1000000,
            SceneItemTransformChanged = 0x2000000,
        }
    }
}
