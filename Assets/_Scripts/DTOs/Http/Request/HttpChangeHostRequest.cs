using Newtonsoft.Json;

public class HttpChangeHostRequest
{
    [JsonProperty("newHostId")]
    public string NewHostID { get; set; }
}