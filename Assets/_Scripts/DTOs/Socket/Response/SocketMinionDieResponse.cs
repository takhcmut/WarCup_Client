using System.IO;
using System.Net;
using System.Text;

public class SocketMinionDieResponse
{
    public string MinionID { get; set; }
    public short OwnerSlot { get; set; }
    
    //2 bytes for minionID length,
    //2 bytes for owner slot,
    public static readonly int MinimumRequireByte = 2 + 2;
    
    public static SocketMinionDieResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short minionIDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (ms.Position + minionIDLength > ms.Length)
            {
                return null;
            }
            string minionID = Encoding.UTF8.GetString(reader.ReadBytes(minionIDLength));
            
            short ownerSlot =  IPAddress.NetworkToHostOrder(reader.ReadInt16());

            return new SocketMinionDieResponse
            {
                MinionID = minionID,
                OwnerSlot = ownerSlot
            };    
        }
    }    
}