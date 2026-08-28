using System.Collections.Generic;
using System.IO;
using System.Net;

public class SocketSyncTestPlayerResponse
{ 
    public short Slot { get; set; }
    public short ChampionID { get; set; }
    
    public static readonly int MinimumRequireByte = 2 + 2;
    
    public static SocketSyncTestPlayerResponse Deserialize(BinaryReader reader)
    {
        short slot = IPAddress.NetworkToHostOrder(reader.ReadInt16());
        short championID = IPAddress.NetworkToHostOrder(reader.ReadInt16());

        return new SocketSyncTestPlayerResponse
        {
            Slot = slot,
            ChampionID = championID
        };
    }
}