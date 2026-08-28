using System.IO;
using System.Net;
using System.Text;
public class SocketPongResponse
{
    public long TimeStamp { get; set; }

    public static SocketPongResponse Deserialize(byte[] data)
    {
        SocketPongResponse response = new SocketPongResponse();
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            response.TimeStamp = IPAddress.NetworkToHostOrder(reader.ReadInt64());
        }
        return response;
    }

}
