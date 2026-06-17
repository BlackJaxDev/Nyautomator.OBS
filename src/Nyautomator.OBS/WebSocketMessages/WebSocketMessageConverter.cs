using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        public class WebSocketMessageConverter : JsonConverter<WebSocketMessage>
        {
            public override WebSocketMessage ReadJson(JsonReader reader, Type objectType, WebSocketMessage? existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                JObject jObject = JObject.Load(reader);

                var op = jObject["op"]?.ToObject<WebSocketOpCode>(serializer) ?? WebSocketOpCode.Hello;
                var d = jObject["d"]?.ToObject(op switch
                {
                    WebSocketOpCode.Hello => typeof(HelloMessage),
                    WebSocketOpCode.Identify => typeof(IdentifyMessage),
                    WebSocketOpCode.Identified => typeof(IdentifiedMessage),
                    WebSocketOpCode.Reidentify => typeof(ReidentifyMessage),
                    WebSocketOpCode.Event => typeof(EventMessage),
                    WebSocketOpCode.Request => typeof(RequestMessage),
                    WebSocketOpCode.RequestResponse => typeof(RequestResponseMessage),
                    WebSocketOpCode.RequestBatch => typeof(RequestBatchMessage),
                    WebSocketOpCode.RequestBatchResponse => typeof(RequestBatchResponseMessage),
                    _ => throw new ArgumentOutOfRangeException(),
                }, serializer) as IMessageData;

                return new()
                {
                    Op = op,
                    Data = d,
                };
            }

            public override void WriteJson(JsonWriter writer, WebSocketMessage? value, JsonSerializer serializer)
            {
                new JObject()
                {
                    { "op", JToken.FromObject(value?.Op ?? WebSocketOpCode.Hello, serializer) },
                    { "d", value?.Data is null ? null : JToken.FromObject(value.Data, serializer) }
                }.WriteTo(writer);
            }
        }
    }
}
