using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

public class SocketMinionCoolDownResponse
{
    public short troopType { get; set; } //2 bytes
    public short coolDownTime { get; set; } //2 bytes

    public static SocketMinionCoolDownResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < 4) // Minimum 4 bytes for two shorts
        {
            return null;
        }

        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms))
        {
            short troopType = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            short coolDownTime = IPAddress.NetworkToHostOrder(reader.ReadInt16());

            return new SocketMinionCoolDownResponse
            {
                troopType = troopType,
                coolDownTime = coolDownTime
            };
        }
    }
}
