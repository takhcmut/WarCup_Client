using System;
using Newtonsoft.Json;

public class HttpAuthHttpResponse : HttpResponse
{
    [JsonProperty("id")]
    public string Id { get; set; }
        
    [JsonProperty("username")]
    public string Username { get; set; }
    
    [JsonProperty("token")]
    public string Token { get; set; }
}
