using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

public class SocketLobbyResponse
{
    public List<SocketPlayerLobbyResponse> Players { get; set; }
    
    //2 bytes from player numbers
    private static readonly int MinimumRequireByte = 2; 
    
    public static SocketLobbyResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short playerNumbers = IPAddress.NetworkToHostOrder(reader.ReadInt16());

            int playerMinimumRequireByte = SocketPlayerLobbyResponse.MinimumRequireByte;
            
            if (ms.Position + playerNumbers * playerMinimumRequireByte > ms.Length)
            {
                return null;
            }

            List<SocketPlayerLobbyResponse> players = new List<SocketPlayerLobbyResponse>();
            for (int i = 0; i < playerNumbers; i++)
            {
                players.Add(SocketPlayerLobbyResponse.Deserialize(reader));
            }

            return new SocketLobbyResponse
            {
                Players = players
            };    
        }
    }
}