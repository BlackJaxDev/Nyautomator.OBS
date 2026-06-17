using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// RequestBatchResponse (OpCode 9)
        /// </summary>
        public class RequestBatchResponseMessage : IMessageData
        {
            [JsonProperty("requestId")]
            public string? RequestId { get; set; }
            
            [JsonProperty("results")]
            public object[]? Results { get; set; }
        }
    }
}
