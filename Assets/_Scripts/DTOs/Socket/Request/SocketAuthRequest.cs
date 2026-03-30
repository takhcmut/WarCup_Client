using System.IO;
using System.Net;
using System.Text;

public class SocketAuthRequest
{
    public string Token { get; set; }
    public string RoomID { get; set; }

    public static byte[] Serialize(SocketAuthRequest socketAuthRequest)
    {
        byte[] tokenBytes = Encoding.UTF8.GetBytes(socketAuthRequest.Token ?? "");
        byte[] roomIdBytes = Encoding.UTF8.GetBytes(socketAuthRequest.RoomID ?? "");
        
        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
                 
            writer.Write(IPAddress.HostToNetworkOrder(tokenBytes.Length));
            writer.Write(tokenBytes);
        
            writer.Write(IPAddress.HostToNetworkOrder(roomIdBytes.Length));
            writer.Write(roomIdBytes);
        
            writer.Flush();
            return ms.ToArray();   
        }
    }
}