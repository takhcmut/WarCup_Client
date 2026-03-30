using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum RoomStatus
{
    WAITING,
    IN_GAME
}
