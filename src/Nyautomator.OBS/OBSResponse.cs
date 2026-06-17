using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        public class OBSResponse
        {
            [JsonProperty("message-id")]
            public string? MessageId { get; set; }

            [JsonProperty("status")]
            public string? Status { get; set; }

            [JsonProperty("error")]
            public string? Error { get; set; }
        }
    }
}
