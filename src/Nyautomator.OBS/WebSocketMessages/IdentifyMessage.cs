using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// Identify (OpCode 1)
        /// </summary>
        public class IdentifyMessage : IMessageData
        {
            [JsonProperty("rpcVersion")]
            public int RpcVersion { get; set; }

            [JsonProperty("authentication")]
            public string? Authentication { get; set; }

            [JsonProperty("eventSubscriptions")]
            public EventSubscription? EventSubscriptions { get; set; } = EventSubscription.All;
        }
    }
}
