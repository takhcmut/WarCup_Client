using System.IO;
using System.Net;
using System.Text;
public class SocketHealthResponse
{
    public string TargetID { get; set; }
    public int NewHealth { get; set; }
    public int MaxHealth { get; set; }
    public int Damage { get; set; }
    public long Timestamp { get; set; }

    //2 bytes from target Id length,
    //4 * 3 bytes for new health, max health and damage
    //8 bytes for timestamp
    private static readonly  int MinimumRequireByte = 2 + 4 * 3 + 8; 
    
    public static SocketHealthResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        var response = new SocketHealthResponse();

        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short targetIDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (ms.Position + targetIDLength > ms.Length)
            {
                return null;
            }
            response.TargetID = Encoding.UTF8.GetString(reader.ReadBytes(targetIDLength));
            
            response.NewHealth = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            response.MaxHealth = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            response.Damage = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            response.Timestamp = IPAddress.NetworkToHostOrder(reader.ReadInt64());
        }

        return response;
    }
}
