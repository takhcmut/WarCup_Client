using System.IO;
using System.Net;
using System.Text;

public class SocketReadyResponse
{
    public short Slot { get; set; }
    public bool IsAllReady { get; set; }
    
    //2 bytes from slot and 1 byte from isAllReady
    private static readonly int MinimumRequireByte = 2 + 1;
    
    public static SocketReadyResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short slot = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            bool isAllReady = reader.ReadBoolean();
            
            return new SocketReadyResponse
            {
                Slot = slot,
                IsAllReady = isAllReady
            };
        }
    }
}