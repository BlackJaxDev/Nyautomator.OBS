using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// Request (OpCode 6)
        /// </summary>
        public class RequestMessage : IMessageData
        {
            [JsonProperty("requestType")]
            public string? RequestType { get; set; }

            [JsonProperty("requestId")]
            public string? RequestId { get; set; }
            
            [JsonProperty("requestData")]
            public object? RequestData { get; set; }
        }
    }
}
