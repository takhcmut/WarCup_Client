using System.IO;
using System.Net;
using System.Text;

public class SocketNormalAttackAnimationResponse
{
    public string AttackerID { get; set; }
    public string TargetID { get; set; }
    public float AttackSpeed { get; set; }
    public long Timestamp {get; set;}

    //2 bytes from attacker ID length,
    //2 bytes from targer ID length,
    //4 bytes from attack speed,
    //8 bytes from timestamp
    private static readonly  int MinimumRequireByte = 2 + 2 + 4 + 8; 
    
    public static SocketNormalAttackAnimationResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        var response = new SocketNormalAttackAnimationResponse();

        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short attackerIDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (ms.Position + attackerIDLength > ms.Length)
            {
                return null;
            }
            response.AttackerID = Encoding.UTF8.GetString(reader.ReadBytes(attackerIDLength));
            
            short targetIDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (ms.Position + targetIDLength > ms.Length)
            {
                return null;
            }
            response.TargetID = Encoding.UTF8.GetString(reader.ReadBytes(targetIDLength));

            response.AttackSpeed = SocketResponseUtilities.ReadNetworkFloat(reader);
            response.Timestamp = IPAddress.NetworkToHostOrder(reader.ReadInt64());
        }

        return response;
    }
}
