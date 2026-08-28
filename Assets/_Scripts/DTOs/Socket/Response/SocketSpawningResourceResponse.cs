using System.IO;
using System.Net;
using System.Text;

public class SocketSpawningResourceResponse
{
    public string ResourceID { get; set; }
    public float XPosition { get; set; }
    public float ZPosition { get; set; }
    public bool IsSmallMine { get; set; }
    public int Health { get; set; }
    
    //2 bytes for resource ID length,
    //4 bytes for xposition,
    //4 bytes for zposition,
    //1 byte for isSmallMine,
    //4 bytes for health
    public static readonly int MinimumRequireByte = 2 + 4 + 4 + 1 + 4;
    
    public static SocketSpawningResourceResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short resourceIDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (ms.Position + resourceIDLength > ms.Length)
            {
                return null;
            }
            string resourceID = Encoding.UTF8.GetString(reader.ReadBytes(resourceIDLength));
            
            float xPos = SocketResponseUtilities.ReadNetworkFloat(reader);
            float zPos = SocketResponseUtilities.ReadNetworkFloat(reader);
            bool isSmallMine = reader.ReadBoolean();
            int health = IPAddress.NetworkToHostOrder(reader.ReadInt32());

            return new SocketSpawningResourceResponse
            {
                ResourceID = resourceID,
                XPosition = xPos,
                ZPosition = zPos,
                IsSmallMine = isSmallMine,
                Health = health
            };
        }
    }    
}