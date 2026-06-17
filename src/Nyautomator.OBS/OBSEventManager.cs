using Nyautomator.Commands;
using Nyautomator.OBS.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Nyautomator.OBS
{
    public interface IEventData { }
    public class OBSEventManager
    {
        // New event: raised whenever any OBS event is handled
        public event Action<OBSEventType, object?>? EventReceived;

        public static Dictionary<OBSEventType, Type?> EventDataDictionary { get; } = new Dictionary<OBSEventType, Type?>()
        {
            { OBSEventType.ExitStarted, null },
            { OBSEventType.VendorEvent, typeof(VendorEvent) },
            { OBSEventType.CustomEvent, typeof(CustomEvent) },

            { OBSEventType.CurrentSceneCollectionChanging, typeof(CurrentSceneCollectionChanging) },
            { OBSEventType.CurrentSceneCollectionChanged, typeof(CurrentSceneCollectionChanged) },
            { OBSEventType.SceneCollectionListChanged, typeof(SceneCollectionListChanged) },
            { OBSEventType.CurrentProfileChanging, typeof(CurrentProfileChanging) },
            { OBSEventType.CurrentProfileChanged, typeof(CurrentProfileChanged) },
            { OBSEventType.ProfileListChanged, typeof(ProfileListChanged) },

            { OBSEventType.SceneCreated, typeof(SceneCreated) },
            { OBSEventType.SceneRemoved, typeof(SceneRemoved) },
            { OBSEventType.SceneNameChanged, typeof(SceneNameChanged) },
            { OBSEventType.CurrentProgramSceneChanged, typeof(CurrentProgramSceneChanged) },
            { OBSEventType.CurrentPreviewSceneChanged, typeof(CurrentPreviewSceneChanged) },
            { OBSEventType.SceneListChanged, typeof(SceneListChanged) },

            { OBSEventType.InputCreated, typeof(InputCreated) },
            { OBSEventType.InputRemoved, typeof(InputRemoved) },
            { OBSEventType.InputNameChanged, typeof(InputNameChanged) },
            { OBSEventType.InputActiveStateChanged, typeof(InputActiveStateChanged) },
            { OBSEventType.InputShowStateChanged, typeof(InputShowStateChanged) },
            { OBSEventType.InputMuteStateChanged, typeof(InputMuteStateChanged) },
            { OBSEventType.InputVolumeChanged, typeof(InputVolumeChanged) },
            { OBSEventType.InputAudioBalanceChanged, typeof(InputAudioBalanceChanged) },
            { OBSEventType.InputAudioSyncOffsetChanged, typeof(InputAudioSyncOffsetChanged) },
            { OBSEventType.InputAudioTracksChanged, typeof(InputAudioTracksChanged) },
            { OBSEventType.InputAudioMonitorTypeChanged, typeof(InputAudioMonitorTypeChanged) },
            { OBSEventType.InputVolumeMeters, typeof(InputVolumeMeters) },

            { OBSEventType.CurrentSceneTransitionChanged, typeof(CurrentSceneTransitionChanged) },
            { OBSEventType.CurrentSceneTransitionDurationChanged, typeof(CurrentSceneTransitionDurationChanged) },
            { OBSEventType.SceneTransitionStarted, typeof(SceneTransitionStarted) },
            { OBSEventType.SceneTransitionEnded, typeof(SceneTransitionEnded) },
            { OBSEventType.SceneTransitionVideoEnded, typeof(SceneTransitionVideoEnded) },

            { OBSEventType.SourceFilterListReindexed, typeof(SourceFilterListReindexed) },
            { OBSEventType.SourceFilterCreated, typeof(SourceFilterCreated) },
            { OBSEventType.SourceFilterRemoved, typeof(SourceFilterRemoved) },
            { OBSEventType.SourceFilterNameChanged, typeof(SourceFilterNameChanged) },
            { OBSEventType.SourceFilterEnableStateChanged, typeof(SourceFilterEnableStateChanged) },

            { OBSEventType.SceneItemCreated, typeof(SceneItemCreated) },
            { OBSEventType.SceneItemRemoved, typeof(SceneItemRemoved) },
            { OBSEventType.SceneItemListReindexed, typeof(SceneItemListReindexed) },
            { OBSEventType.SceneItemEnableStateChanged, typeof(SceneItemEnableStateChanged) },
            { OBSEventType.SceneItemLockStateChanged, typeof(SceneItemLockStateChanged) },
            { OBSEventType.SceneItemSelected, typeof(SceneItemSelected) },
            { OBSEventType.SceneItemTransformChanged, typeof(SceneItemTransformChanged) },
            { OBSEventType.StreamStateChanged, typeof(StreamStateChanged) },
            { OBSEventType.RecordStateChanged, typeof(RecordStateChanged) },
            { OBSEventType.ReplayBufferStateChanged, typeof(ReplayBufferStateChanged) },
            { OBSEventType.VirtualcamStateChanged, typeof(VirtualcamStateChanged) },
            { OBSEventType.ReplayBufferSaved, typeof(ReplayBufferSaved) },

            { OBSEventType.MediaInputPlaybackStarted, typeof(MediaInputPlaybackStarted) },
            { OBSEventType.MediaInputPlaybackEnded, typeof(MediaInputPlaybackEnded) },
            { OBSEventType.MediaInputActionTriggered, typeof(MediaInputActionTriggered) },

            { OBSEventType.StudioModeStateChanged, typeof(StudioModeStateChanged) },
            { OBSEventType.ScreenshotSaved, typeof(ScreenshotSaved) }
        };

        public void HandleEvent(OBSEventType eventType, object? eventData)
        {
            Console.WriteLine($"{eventType}_{eventData?.GetType()?.FullName ?? "null"}");
            // Raise event for listeners (e.g., automation engine)
            try { EventReceived?.Invoke(eventType, eventData); } catch { }
        }
    }

    public class ScreenshotSaved : IEventData
    {
        [JsonProperty("savedScreenshotPath")]
        public string? SavedScreenshotPath { get; set; }
    }

    public class StudioModeStateChanged : IEventData
    {
        [JsonProperty("studioModeEnabled")]
        public bool StudioModeEnabled { get; set; }
    }

    public class MediaInputActionTriggered : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("mediaAction")]
        public ObsMediaInputAction MediaAction { get; set; }
    }

    public enum ObsMediaInputAction
    {
        OBS_WEBSOCKET_MEDIA_INPUT_ACTION_NONE,
        OBS_WEBSOCKET_MEDIA_INPUT_ACTION_PLAY,
        OBS_WEBSOCKET_MEDIA_INPUT_ACTION_PAUSE,
        OBS_WEBSOCKET_MEDIA_INPUT_ACTION_STOP,
        OBS_WEBSOCKET_MEDIA_INPUT_ACTION_RESTART,
        OBS_WEBSOCKET_MEDIA_INPUT_ACTION_NEXT,
        OBS_WEBSOCKET_MEDIA_INPUT_ACTION_PREVIOUS,
    }

    public class MediaInputPlaybackEnded : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }
    }

    public class MediaInputPlaybackStarted : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }
    }

    public class ReplayBufferSaved : IEventData
    {
        [JsonProperty("savedReplayPath")]
        public string? SavedReplayPath { get; set; }
    }

    public class VirtualcamStateChanged : IEventData
    {
        [JsonProperty("outputActive")]
        public bool OutputActive { get; set; }

        [JsonProperty("outputState")]
        public string? OutputState { get; set; }
    }

    public class ReplayBufferStateChanged : IEventData
    {
        [JsonProperty("outputActive")]
        public bool OutputActive { get; set; }

        [JsonProperty("outputState")]
        public string? OutputState { get; set; }
    }

    public class RecordStateChanged : IEventData
    {
        [JsonProperty("outputActive")]
        public bool OutputActive { get; set; }

        [JsonProperty("outputState")]
        public string? OutputState { get; set; }

        [JsonProperty("outputPath")]
        public string? OutputPath { get; set; }
    }

    public class StreamStateChanged : IEventData
    {
        [JsonProperty("outputActive")]
        public bool OutputActive { get; set; }

        [JsonProperty("outputState")]
        public string? OutputState { get; set; }
    }

    public class SceneItemTransformChanged : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }

        [JsonProperty("sceneItemId")]
        public int SceneItemId { get; set; }

        [JsonProperty("sceneItemTransform")]
        public object? SceneItemTransform { get; set; }
    }

    public class SceneItemSelected : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }

        [JsonProperty("sceneItemId")]
        public int SceneItemId { get; set; }
    }

    public class SceneItemLockStateChanged : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }
        
        [JsonProperty("sceneItemId")]
        public int SceneItemId { get; set; }
        
        [JsonProperty("sceneItemLocked")]
        public bool SceneItemLocked { get; set; }
    }

    public class SceneItemEnableStateChanged : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }

        [JsonProperty("sceneItemId")]
        public int SceneItemId { get; set; }

        [JsonProperty("sceneItemEnabled")]
        public bool SceneItemEnabled { get; set; }
    }

    public class SceneItemListReindexed : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }

        [JsonProperty("sceneItems")]
        public List<object>? SceneItems { get; set; }
    }

    public class SceneItemRemoved : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }

        [JsonProperty("sourceName")]
        public string? SourceName { get; set; }

        [JsonProperty("sceneItemId")]
        public int SceneItemId { get; set; }
    }

    public class SceneItemCreated : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }

        [JsonProperty("sourceName")]
        public string? SourceName { get; set; }

        [JsonProperty("sceneItemId")]
        public int SceneItemId { get; set; }
        
        [JsonProperty("sceneItemIndex")]
        public int SceneItemIndex { get; set; }
    }

    public class SourceFilterEnableStateChanged : IEventData
    {
        [JsonProperty("sourceName")]
        public string? SourceName { get; set; }

        [JsonProperty("filterName")]
        public string? FilterName { get; set; }

        [JsonProperty("filterEnabled")]
        public bool FilterEnabled { get; set; }
    }

    public class SourceFilterNameChanged : IEventData
    {
        [JsonProperty("sourceName")]
        public string? SourceName { get; set; }
        
        [JsonProperty("oldFilterName")]
        public string? OldFilterName { get; set; }

        [JsonProperty("filterName")]
        public string? FilterName { get; set; }
    }

    public class SourceFilterRemoved : IEventData
    {
        [JsonProperty("sourceName")]
        public string? SourceName { get; set; }

        [JsonProperty("filterName")]
        public string? FilterName { get; set; }
    }

    public class SourceFilterCreated : IEventData
    {
        [JsonProperty("sourceName")]
        public string? SourceName { get; set; }

        [JsonProperty("filterName")]
        public string? FilterName { get; set; }
        
        [JsonProperty("filterKind")]
        public string? FilterKind { get; set; }

        [JsonProperty("filterIndex")]
        public int FilterIndex { get; set; }

        [JsonProperty("filterSettings")]
        public object? FilterSettings { get; set; }
        
        [JsonProperty("defaultFilterSettings")]
        public object? DefaultFilterSettings { get; set; }
    }

    public class SourceFilterListReindexed : IEventData
    {
        [JsonProperty("sourceName")]
        public string? SourceName { get; set; }

        [JsonProperty("filters")]
        public List<object>? Filters { get; set; }
    }

    public class SceneTransitionVideoEnded : IEventData
    {
        [JsonProperty("transitionName")]
        public string? TransitionName { get; set; }
    }

    public class SceneTransitionEnded : IEventData
    {
        [JsonProperty("transitionName")]
        public string? TransitionName { get; set; }
    }

    public class SceneTransitionStarted : IEventData
    {
        [JsonProperty("transitionName")]
        public string? TransitionName { get; set; }
    }

    public class CurrentSceneTransitionDurationChanged : IEventData
    {
        [JsonProperty("transitionDuration")]
        public int TransitionDuration { get; set; }
    }

    public class CurrentSceneTransitionChanged : IEventData
    {
        [JsonProperty("transitionName")]
        public string? TransitionName { get; set; }
    }

    public class InputVolumeMeters : IEventData
    {
        [JsonProperty("inputs")]
        public List<object>? Inputs { get; set; }
    }

    public class InputAudioMonitorTypeChanged : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }
        
        [JsonProperty("monitorType")]
        public string? MonitorType { get; set; }
    }

    public class InputAudioTracksChanged : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }

        [JsonProperty("inputAudioTracks")]
        public object? InputAudioTracks { get; set; }
    }

    public class InputAudioSyncOffsetChanged : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }
        
        [JsonProperty("inputAudioSyncOffset")]
        public int InputAudioSyncOffset { get; set; }
    }

    public class InputAudioBalanceChanged : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }

        [JsonProperty("inputAudioBalance")]
        public int InputAudioBalance { get; set; }
    }

    public class InputVolumeChanged : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }

        [JsonProperty("inputVolumeMul")]
        public int InputVolumeMul { get; set; }

        [JsonProperty("inputVolumeDb")]
        public int InputVolumeDb { get; set; }
    }

    public class InputMuteStateChanged : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }
        
        [JsonProperty("inputMuted")]
        public bool InputMuted { get; set; }
    }

    public class InputShowStateChanged : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }
        
        [JsonProperty("videoShowing")]
        public bool VideoShowing { get; set; }
    }

    public class InputActiveStateChanged : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }

        [JsonProperty("videoActive")]
        public bool VideoActive { get; set; }
    }

    public class InputNameChanged : IEventData
    {
        [JsonProperty("oldInputName")]
        public string? OldInputName { get; set; }

        [JsonProperty("inputName")]
        public string? InputName { get; set; }
    }

    public class InputRemoved : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }
    }

    public class InputCreated : IEventData
    {
        [JsonProperty("inputName")]
        public string? InputName { get; set; }

        [JsonProperty("inputKind")]
        public string? InputKind { get; set; }

        [JsonProperty("unversionedInputKind")]
        public string? UnversionedInputKind { get; set; }

        [JsonProperty("inputSettings")]
        public object? InputSettings { get; set; }
        
        [JsonProperty("defaultInputSettings")]
        public object? DefaultInputSettings { get; set; }
    }

    public class SceneListChanged : IEventData
    {
        [JsonProperty("scenes")]
        public List<object>? Scenes { get; set; }
    }

    public class CurrentPreviewSceneChanged : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }
    }

    public class CurrentProgramSceneChanged : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }
    }

    public class SceneNameChanged : IEventData
    {
        [JsonProperty("oldSceneName")]
        public string? OldSceneName { get; set; }

        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }
    }

    public class SceneRemoved : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }

        [JsonProperty("isGroup")]
        public bool IsGroup { get; set; }
    }

    public class SceneCreated : IEventData
    {
        [JsonProperty("sceneName")]
        public string? SceneName { get; set; }

        [JsonProperty("isGroup")]
        public bool IsGroup { get; set; }
    }

    public class ProfileListChanged : IEventData
    {
        [JsonProperty("profiles")]
        public List<string>? Profiles { get; set; }
    }

    public class CurrentProfileChanged : IEventData
    {
        [JsonProperty("profileName")]
        public string? ProfileName { get; set; }
    }

    public class CurrentProfileChanging : IEventData
    {
        [JsonProperty("profileName")]
        public string? ProfileName { get; set; }
    }

    public class SceneCollectionListChanged : IEventData
    {
        [JsonProperty("sceneCollections")]
        public List<string>? SceneCollections { get; set; }
    }

    public class CurrentSceneCollectionChanged : IEventData
    {
        [JsonProperty("sceneCollectionName")]
        public string? SceneCollectionName { get; set; }
    }

    public class CurrentSceneCollectionChanging : IEventData
    {
        [JsonProperty("sceneCollectionName")]
        public string? SceneCollectionName { get; set; }
    }

    public class CustomEvent : IEventData
    {
        [JsonProperty("eventData")]
        public object? EventData { get; set; }
    }

    public class VendorEvent : IEventData
    {
        [JsonProperty("vendorName")]
        public string? VendorName { get; set; }

        [JsonProperty("eventType")]
        public string? EventType { get; set; }

        [JsonProperty("eventData")]
        public object? EventData { get; set; }
    }
}