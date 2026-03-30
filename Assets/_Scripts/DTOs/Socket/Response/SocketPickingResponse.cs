using System.IO;
using System.Net;
using System.Text;

public class SocketPickingResponse
{
     public short Slot {get; set;}
     public short ChampionID {get; set;}
     
     //2 bytes from slots and 2 bytes from championID
     private static readonly int MinimumRequireByte = 2 + 2;
     
     public static SocketPickingResponse Deserialize(byte[] data)
     {
          if (data == null || data.Length < MinimumRequireByte)
          {
               return null;
          }
        
          using (var ms = new MemoryStream(data))
          using (var reader = new BinaryReader(ms, Encoding.UTF8))
          {
               short slot = IPAddress.NetworkToHostOrder(reader.ReadInt16());
               short championID = IPAddress.NetworkToHostOrder(reader.ReadInt16());

               return new SocketPickingResponse
               {
                    Slot = slot,
                    ChampionID = championID
               };
          }
     }
}