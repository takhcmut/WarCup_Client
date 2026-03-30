using Newtonsoft.Json;

public class HttpAuthRequest
{
    [JsonProperty("username")]
    public string Username { get; set; }
    
    [JsonProperty("password")]
    public string Password { get; set; }
}
