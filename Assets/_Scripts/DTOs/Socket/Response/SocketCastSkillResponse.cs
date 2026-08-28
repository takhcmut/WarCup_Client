using System.IO;
using System.Net;
using System.Text;
using UnityEngine;

public class SocketCastSkillResponse
{
    public string AttackerID { get; set; }
    public float XMousePos { get; set; }
    public float ZMousePos { get; set; }
    public float NewXPos { get; set; }
    public float NewZPos { get; set; }
    public float SkillLength { get; set; }
    public long Timestamp { get; set; }
    
    //2 bytes from attacker ID length,
    //4 bytes from XDirect and 4 bytes from YDirect,
    //4 bytes from skill length
    //8 bytes from timestamp
    private static readonly int MinimumRequireByte = 2 + 4 + 4 + 4 + 8;
    
    public static SocketCastSkillResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short IDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (ms.Position + IDLength > ms.Length)
            {
                return null;
            }
            string id = Encoding.UTF8.GetString(reader.ReadBytes(IDLength));
            
            float xMouseDirect = SocketResponseUtilities.ReadNetworkFloat(reader);
            float zMouseDirect = SocketResponseUtilities.ReadNetworkFloat(reader);
            
            float NewXDirect = SocketResponseUtilities.ReadNetworkFloat(reader);
            float NewZDirect = SocketResponseUtilities.ReadNetworkFloat(reader);
            
            float skillLength = SocketResponseUtilities.ReadNetworkFloat(reader);
            
            long timestamp = IPAddress.NetworkToHostOrder(reader.ReadInt64()); 
                
            return new SocketCastSkillResponse
            {
                AttackerID = id,
                XMousePos = xMouseDirect,
                ZMousePos = zMouseDirect,
                NewXPos = NewXDirect,
                NewZPos = NewZDirect,
                SkillLength = skillLength,
                Timestamp = timestamp
            };
        }
    }
}
