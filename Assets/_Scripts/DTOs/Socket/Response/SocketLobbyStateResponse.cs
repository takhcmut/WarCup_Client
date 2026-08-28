using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

public class SocketLobbyStateResponse
{
    public class PlayerPickingState
    {
        public short Slot { get; set; } //2
        public short ChampionID { get; set; } //2
        public bool IsReady { get; set; } //1
        
        //2 bytes from slot, 2 bytes from championID and 1 byte from isReady
        public static readonly int MinimumRequireByte = 2 + 2 + 1;
        
        public static PlayerPickingState Deserialize(BinaryReader reader)
        {
            short slot = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            short championID =  IPAddress.NetworkToHostOrder(reader.ReadInt16());
            bool isReady = reader.ReadBoolean();

            return new PlayerPickingState
            {
                Slot = slot,
                ChampionID = championID,
                IsReady = isReady
            };
        }
    }
    
    public List<PlayerPickingState> Players { get; set; }
    
    //2 bytes from player picking state numbers
    private static readonly int MinimumRequireByte = 2; 
    
    public static SocketLobbyStateResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short playerNumbers = IPAddress.NetworkToHostOrder(reader.ReadInt16());

            int playerMinimumRequireByte = PlayerPickingState.MinimumRequireByte;
            
            if (ms.Position + playerNumbers * playerMinimumRequireByte > ms.Length)
            {
                return null;
            }

            List<PlayerPickingState> players = new List<PlayerPickingState>();
            for (int i = 0; i < playerNumbers; i++)
            {
                players.Add(PlayerPickingState.Deserialize(reader));
            }

            return new SocketLobbyStateResponse
            {
                Players = players
            };    
        }
    }  
}