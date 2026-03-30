using System.IO;
using System.Net;
using System.Text;

public class SocketAuthResponse
{
    public int StatusCode { get; set; } 
    public string Message { get; set; }

    //4 bytes from status code and 4 bytes from message length
    private static readonly  int MinimumRequireByte = 4 + 4; 
    
    public static SocketAuthResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            int statusCode = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            int messageLength = IPAddress.NetworkToHostOrder(reader.ReadInt32());

            if (ms.Position + messageLength > ms.Length)
            {
                return null;
            }
        
            string message = Encoding.UTF8.GetString(reader.ReadBytes(messageLength));   
            
            return new SocketAuthResponse
            {
                StatusCode = statusCode, 
                Message = message
            };
        }
    }
}