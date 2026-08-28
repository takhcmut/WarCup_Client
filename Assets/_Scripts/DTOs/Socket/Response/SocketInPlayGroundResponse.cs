using System.IO;
using System.Net;
using System.Text;

public class SocketInPlayGroundResponse
{ 
    public bool IsInside { get; set; }
    
    //1 byte from IsInside
    private static readonly int MinimumRequireByte = 1; 
    
    public static SocketInPlayGroundResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        var response = new SocketInPlayGroundResponse();

        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            response.IsInside = reader.ReadBoolean();
        }

        return response;
    }
}