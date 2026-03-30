using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[JsonConverter(typeof(StringEnumConverter))]
public enum RoomVisibility
{
    PUBLIC,
    LOCKED,
    HIDDEN
}
