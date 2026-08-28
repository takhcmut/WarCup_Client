using System.IO;
using System.Net;
using System.Text;

public class SocketGoldResponse
{ 
    public int GoldAmount { get; set; }
     
    //4 bytes from gold amount
    private static readonly int MinimumRequireByte = 4; 
    
    public static SocketGoldResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        var response = new SocketGoldResponse();

        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            response.GoldAmount = IPAddress.NetworkToHostOrder(reader.ReadInt32());
        }

        return response;
    }
}