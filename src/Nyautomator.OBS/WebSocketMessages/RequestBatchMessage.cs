using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// RequestBatch (OpCode 8)
        /// </summary>
        public class RequestBatchMessage : IMessageData
        {
            [JsonProperty("requestId")]
            public string? RequestId { get; set; }

            [JsonProperty("haltOnFailure")]
            public bool? HaltOnFailure { get; set; }

            [JsonConverter(typeof(StringEnumConverter))]
            [JsonProperty("executionType")]
            public RequestBatchExecutionType ExecutionType { get; set; }

            [JsonProperty("requests")]
            public object[]? Requests { get; set; }
        }
    }
}
