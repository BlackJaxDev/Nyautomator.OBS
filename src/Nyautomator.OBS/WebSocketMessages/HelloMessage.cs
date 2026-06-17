using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// Hello (OpCode 0)
        /// </summary>
        public class HelloMessage : IMessageData
        {
            [JsonProperty("obsWebSocketVersion")]
            public string? OBSWebSocketVersion { get; set; }

            [JsonProperty("rpcVersion")]
            public int RpcVersion { get; set; }

            [JsonProperty("authentication")]
            public AuthenticationData? Authentication { get; set; }
        }
    }
}
