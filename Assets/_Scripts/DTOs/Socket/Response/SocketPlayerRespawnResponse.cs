using System.IO;
using System.Net;
using System.Text;

public class SocketPlayerRespawnResponse 
{
    public string playerID;
    public float x;
    public float z;
    public float rotate;
    public int maxHP;

    public static SocketPlayerRespawnResponse Deserialize(byte[] data)
    {
        var response = new SocketPlayerRespawnResponse();

        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short idByteLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            response.playerID = Encoding.UTF8.GetString(reader.ReadBytes(idByteLength));
            response.x = SocketResponseUtilities.ReadNetworkFloat(reader); 
            response.z = SocketResponseUtilities.ReadNetworkFloat(reader); 
            response.rotate = SocketResponseUtilities.ReadNetworkFloat(reader);
            response.maxHP = IPAddress.NetworkToHostOrder(reader.ReadInt32()); 
        }
        return response;
    }
}
