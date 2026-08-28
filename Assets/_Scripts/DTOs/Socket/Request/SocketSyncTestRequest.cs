using System.IO;
using System.Net;
using System.Text;

public class SocketSyncTestRequest
{
    public string GameID { get; set; }

    public static byte[] Serialize(SocketSyncTestRequest socketSyncTestRequest)
    {
        byte[] gameIDBytes = Encoding.UTF8.GetBytes(socketSyncTestRequest.GameID ?? "");
        
        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(IPAddress.HostToNetworkOrder((short)gameIDBytes.Length));
            writer.Write(gameIDBytes);
        
            writer.Flush();
            return ms.ToArray();
        }
    }     
}