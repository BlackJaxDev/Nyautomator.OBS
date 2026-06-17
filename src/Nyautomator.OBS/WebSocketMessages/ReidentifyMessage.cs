using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        /// <summary>
        /// Reidentify (OpCode 3)
        /// </summary>
        public class ReidentifyMessage : IMessageData
        {
            [JsonProperty("eventSubscriptions")]
            public EventSubscription? EventSubscriptions { get; set; }
        }
    }
}
