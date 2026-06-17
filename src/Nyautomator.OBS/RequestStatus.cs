using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        public class RequestStatus
        {
            [JsonProperty("result")]
            public bool Result { get; set; }

            [JsonProperty("code")]
            public int Code { get; set; }

            [JsonProperty("comment")]
            public string? Comment { get; set; }
        }
    }
}
