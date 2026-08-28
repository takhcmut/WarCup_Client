using UnityEngine;
using Newtonsoft.Json;

public class HttpLogOutRequest
{   
    [JsonProperty("token")]
    public string Token { get; set; }
}
