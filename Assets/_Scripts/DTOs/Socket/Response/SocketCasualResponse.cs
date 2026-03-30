using System.IO;
using System.Net;
using System.Text;

public class SocketCasualResponse
{
     public string Message { get; set; }

     //4 bytes from message length
     private static readonly int MinimumRequireByte = 4; 
     
     public static SocketCasualResponse Deserialize(byte[] data)
     {
          if (data == null || data.Length < MinimumRequireByte)
          {
               return null;
          }
          
          using (var ms = new MemoryStream(data))
          using (var reader = new BinaryReader(ms, Encoding.UTF8))
          {
               int messageByteLength = IPAddress.NetworkToHostOrder(reader.ReadInt32());
        
               if (ms.Position + messageByteLength > ms.Length)
               {
                    return null;
               }
        
               string message = Encoding.UTF8.GetString(reader.ReadBytes(messageByteLength));

               return new SocketCasualResponse
               {
                    Message = message
               };    
          }
     }
}