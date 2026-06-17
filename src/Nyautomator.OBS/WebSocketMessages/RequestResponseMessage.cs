using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// RequestResponse (OpCode 7)
        /// </summary>
        public class RequestResponseMessage : IMessageData
        {
            [JsonProperty("requestType")]
            public string? RequestType { get; set; }

            [JsonProperty("requestId")]
            public string? RequestId { get; set; }

            [JsonProperty("requestStatus")]
            public RequestStatus? RequestStatus { get; set; }

            // OBS v5 uses 'responseData' for the payload
            [JsonProperty("responseData")]
            public object? ResponseData { get; set; }
        }
    }
}
