using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        public class AuthenticationData
        {
            [JsonProperty("challenge")]
            public string? Challenge { get; set; }

            [JsonProperty("salt")]
            public string? Salt { get; set; }
        }
    }
}
