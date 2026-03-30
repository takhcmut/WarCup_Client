using Newtonsoft.Json;

public class HttpJoinRoomRequest
{
    [JsonProperty("password")]
    public string Password { get; set; }
}
