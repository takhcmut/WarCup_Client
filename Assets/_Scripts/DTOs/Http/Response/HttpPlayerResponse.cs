using Newtonsoft.Json;

public class HttpPlayerResponse : HttpResponse
{
    [JsonProperty("id")]
    public string Id { get; set; }
    
    [JsonProperty("username")]
    public string Username { get; set; }
}
