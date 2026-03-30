using Newtonsoft.Json;
using System;

public class HttpResponse
{
    [JsonProperty("status")]
    public int Status { get; set; }
    
    [JsonProperty("message")]
    public string Message { get; set; }
    
    [JsonProperty("data")]
    public object Data { get; set; }
    
    [JsonProperty("timestamp")]
    public DateTime Timestamp{ get; set; }
}
