using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine.UIElements;

public class HttpRoomResponse : HttpResponse
{
    [JsonProperty("id")]
    public string Id { get; set; }
    
    [JsonProperty("name")]
    public string Name { get; set; }
    
    [JsonProperty("host")]
    public HttpPlayerResponse Host { get; set; }
    
    [JsonProperty("players")]
    public List<HttpPlayerResponse> Players { get; set; }
    
    [JsonProperty("maxPlayers")]
    public int MaxPlayers { get; set; }
    
    [JsonProperty("status")]
    public RoomStatus RoomStatus { get; set; }

    [JsonProperty("visibility")]
    public RoomVisibility RoomVisibility { get; set; }
}
