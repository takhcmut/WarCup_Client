using System.IO;
using System.Net;

public class SocketPlayerRespawnTimeResponse
{
   public short respawnTime;

    public static SocketPlayerRespawnTimeResponse Deserialize(byte[] data)
    {
        var response = new SocketPlayerRespawnTimeResponse();
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms))
        {
            short respawnTime = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            response.respawnTime = respawnTime;
        }
        return response;
    }
}
