using Newtonsoft.Json;

public class HttpCreateRoomRequest
{
    [JsonProperty("name")]
    public string RoomName { get; set; }
    
    [JsonProperty("maxPlayers")]
    public int MaxPlayers { get; set; }
    
    [JsonProperty("visibility")]
    public RoomVisibility RoomVisibility { get; set; }
    
    [JsonProperty("password")]
    public string Password { get; set; }
}
