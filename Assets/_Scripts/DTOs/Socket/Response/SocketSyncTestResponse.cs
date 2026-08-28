using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

public class SocketSyncTestResponse
{
    public List<SocketSyncTestPlayerResponse> Players { get; set; }
    
    private static readonly int MinimumRequireByte = 2; 
    
    public static SocketSyncTestResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            int playerNumbers = IPAddress.NetworkToHostOrder(reader.ReadInt16());

            int playerMinimumRequireByte = SocketSyncTestPlayerResponse.MinimumRequireByte;
            
            if (ms.Position + playerNumbers * playerMinimumRequireByte > ms.Length)
            {
                return null;
            }

            List<SocketSyncTestPlayerResponse> players = new List<SocketSyncTestPlayerResponse>();
            for (int i = 0; i < playerNumbers; i++)
            {
                players.Add(SocketSyncTestPlayerResponse.Deserialize(reader));
            }

            return new SocketSyncTestResponse
            {
                Players = players
            };    
        }
    }
}