namespace Nyautomator.OBS
{
    public partial class OBSInterface
    {
        public enum RequestBatchExecutionType
        {
            None = -1,
            SerialRealtime,
            SerialFrame,
            Parallel
        }
    }
}
