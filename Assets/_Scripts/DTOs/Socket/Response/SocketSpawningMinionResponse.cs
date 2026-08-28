using System.IO;
using System.Net;
using System.Text;

public class SocketSpawningMinionResponse
{
    public string MinionID { get; set; }
    public short MinionType { get; set; }
    public short OwnerSlot { get; set; }
    public float XPosition { get; set; }
    public float ZPosition { get; set; }
    public float YRotate { get; set; }
    public int MaxHealth { get; set; }
    public long TimeStamp { get; set; }

    //2 bytes for minionID length,
    //2 bytes for minion type,
    //2 bytes for owner slot,
    //4 bytes for xposition,
    //4 bytes for zposition,
    //8 bytes for timestamp
    public static readonly int MinimumRequireByte = 2 + 2 + 2 + 4 + 4 + 8;
    
    public static SocketSpawningMinionResponse Deserialize(byte[] data)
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

            short minionType = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            short ownerSlot =  IPAddress.NetworkToHostOrder(reader.ReadInt16());
            float xPos = SocketResponseUtilities.ReadNetworkFloat(reader);
            float zPos = SocketResponseUtilities.ReadNetworkFloat(reader);
            float yRot = SocketResponseUtilities.ReadNetworkFloat(reader);
            int maxHealth =  IPAddress.NetworkToHostOrder(reader.ReadInt32());
            long timeStamp = IPAddress.NetworkToHostOrder(reader.ReadInt64());

            return new SocketSpawningMinionResponse
            {
                MinionID = minionID,
                MinionType = minionType,
                OwnerSlot = ownerSlot,
                XPosition = xPos,
                ZPosition = zPos,
                YRotate = yRot,
                MaxHealth = maxHealth,
                TimeStamp = timeStamp
            };    
        }
    }    
}