using Newtonsoft.Json;

namespace Nyautomator.OBS
{
    public class AvatarConfig
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("parameters")]
        public AvatarParameter[]? Parameters { get; set; }
    }

    public class AvatarParameter
    {
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("input")]
        public ParameterInput? Input { get; set; }

        [JsonProperty("output")]
        public ParameterOutput? Output { get; set; }
    }

    public class ParameterInput
    {
        [JsonProperty("address")]
        public string? Address { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    public class ParameterOutput
    {
        [JsonProperty("address")]
        public string? Address { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }
    }
}
