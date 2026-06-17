using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// Identified (OpCode 2)
        /// </summary>
        public class IdentifiedMessage : IMessageData
        {
            [JsonProperty("negotiatedRpcVersion")]
            public int NegotiatedRpcVersion { get; set; }
        }
    }
}
