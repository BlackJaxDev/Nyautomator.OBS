namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        public enum WebSocketOpCode
        {
            Hello,
            Identify,
            Identified,
            Reidentify,
            Event = 5,
            Request,
            RequestResponse,
            RequestBatch,
            RequestBatchResponse,
        }
    }
}
