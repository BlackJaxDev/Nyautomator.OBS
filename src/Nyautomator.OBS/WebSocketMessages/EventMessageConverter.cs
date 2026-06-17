using Nyautomator.OBS.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        public class EventMessageConverter : JsonConverter<EventMessage>
        {
            public override EventMessage ReadJson(JsonReader reader, Type objectType, EventMessage? existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                JObject jObject = JObject.Load(reader);

                var type = jObject["eventType"]?.ToObject<OBSEventType>(serializer) ?? OBSEventType.ExitStarted;
                var intent = jObject["eventIntent"]?.ToObject<int>(serializer) ?? 1;
                Type? dataType = OBSEventManager.EventDataDictionary[type];
                var data = dataType == null ? null : jObject["eventData"]?.ToObject(dataType, serializer) as IEventData;

                return new()
                {
                    EventType = type,
                    EventIntent = intent,
                    EventData = data,
                };
            }

            public override void WriteJson(JsonWriter writer, EventMessage? value, JsonSerializer serializer)
            {
                new JObject()
                {
                    { "eventType", JToken.FromObject(value?.EventType ?? OBSEventType.ExitStarted, serializer) },
                    { "eventIntent", JToken.FromObject(value?.EventIntent ?? 1, serializer) },
                    { "eventData", value?.EventData is null ? null : JToken.FromObject(value.EventData, serializer) },

                }.WriteTo(writer);
            }
        }
    }
}
