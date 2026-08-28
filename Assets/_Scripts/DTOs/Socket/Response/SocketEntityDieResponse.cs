using System.IO;
using System.Net;
using System.Text;
public class SocketEntityDieResponse
{
    public string ID { get; set; }

    public static SocketEntityDieResponse Deserialize(byte[] data)
    {
        var response = new SocketEntityDieResponse();
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
            {
                short idByteLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
                if (ms.Position + idByteLength > ms.Length) return null;
                
                response.ID = Encoding.UTF8.GetString(reader.ReadBytes(idByteLength));
   
            }
        return response;
    }
}