using System.IO;
using System.Net;
using System.Text;

public class SocketPlayerLobbyResponse
{
    public string Username { get; set; }
    public short Slot { get; set; }

    //4 bytes from username length and 2 bytes from slot
    public static readonly int MinimumRequireByte = 4 + 2;
    
    public static SocketPlayerLobbyResponse Deserialize(BinaryReader reader)
    {
        int usernameByteLength = IPAddress.NetworkToHostOrder(reader.ReadInt32());
        
        if (reader.BaseStream.Position + usernameByteLength > reader.BaseStream.Length)
        {
            return null;
        }
        
        string username = Encoding.UTF8.GetString(reader.ReadBytes(usernameByteLength));
        short slot = IPAddress.NetworkToHostOrder(reader.ReadInt16());

        return new SocketPlayerLobbyResponse
        {
            Username = username,
            Slot = slot
        };
    }
}