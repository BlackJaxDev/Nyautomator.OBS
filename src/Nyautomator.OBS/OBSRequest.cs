using Nyautomator.OBS.Requests;
using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        public class OBSRequest
        {
            [JsonProperty("request-type")]
            public OBSRequestType RequestType { get; set; }

            [JsonProperty("message-id")]
            public string? MessageId { get; set; }
            
            [JsonProperty("auth")]
            public string? Auth { get; set; }
        }
    }
}
