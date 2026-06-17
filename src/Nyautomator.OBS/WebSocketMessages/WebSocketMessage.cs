using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        [JsonConverter(typeof(WebSocketMessageConverter))]
        public class WebSocketMessage
        {
            [JsonProperty("op")]
            public WebSocketOpCode Op { get; set; }
            
            [JsonProperty("d")]
            public IMessageData? Data { get; set; }
        }
    }
}
