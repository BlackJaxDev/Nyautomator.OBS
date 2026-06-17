using Nyautomator.OBS.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// Event (OpCode 5)
        /// </summary>
        [JsonConverter(typeof(EventMessageConverter))]
        public class EventMessage : IMessageData
        {
            [JsonConverter(typeof(StringEnumConverter))]
            [JsonProperty("eventType")]
            public OBSEventType EventType { get; set; }

            [JsonProperty("eventIntent")]
            public int EventIntent { get; set; }

            [JsonProperty("eventData")]
            public IEventData? EventData { get; set; }
        }
    }
}
