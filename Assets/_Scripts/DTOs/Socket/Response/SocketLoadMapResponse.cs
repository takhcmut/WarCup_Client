using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

public class SocketLoadMapResponse
{
    public class SocketLoadPlayerResponse
    {
        public short Slot { get; set; }
        public string ID { get; set; }
        public short ChampionType { get; set; }
        public string Username { get; set; }
        public float XPosition { get; set; }
        public float ZPosition { get; set; }
        public float YRotate { get; set; }
        public int MaxHealth { get; set; }

        public class Tower
        {
            public string TowerID { get; set; }
            public float XTowerPosition { get; set; }
            public float ZTowerPosition { get; set; }
            public float YTowerRotate { get; set; }

            public static Tower Deserialize(BinaryReader reader)
            {
                short IDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
                if (reader.BaseStream.Position + IDLength > reader.BaseStream.Length)
                {
                    return null;
                }
                string id = Encoding.UTF8.GetString(reader.ReadBytes(IDLength));
                
                return new Tower
                {
                    TowerID = id,
                    XTowerPosition = SocketResponseUtilities.ReadNetworkFloat(reader),
                    ZTowerPosition = SocketResponseUtilities.ReadNetworkFloat(reader),
                    YTowerRotate = SocketResponseUtilities.ReadNetworkFloat(reader)
                };
            }
        }

        public List<Tower> Towers { get; set; } = new List<Tower>();

        public string BurgID { get; set; }
        public float XBurgPosition { get; set; }
        public float ZBurgPosition { get; set; }
        public float YBurgRotate { get; set; }

        //2 bytes for slot,
        //2 bytes for playerID length,
        //2 bytes for champion type,
        //2 bytes for username length,
        //4 bytes for xposition,
        //4 bytes for yposition,
        //4 bytes for rotate,
        //4 bytes for max health,
        //2 bytes for list Tower length,
        //4 * 3 bytes for Burg data


        public static readonly int MinimumRequireByte = 2 + 2 + 2 + 2 +
                                                        4 + 4 + 4 + 4 + 
                                                        2 + 4 * 3;
    
        public static SocketLoadPlayerResponse Deserialize(BinaryReader reader)
        {
            short slot = IPAddress.NetworkToHostOrder(reader.ReadInt16());
        
            short IDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (reader.BaseStream.Position + IDLength > reader.BaseStream.Length)
            {
                return null;
            }
            string id = Encoding.UTF8.GetString(reader.ReadBytes(IDLength));
            
            short championType = IPAddress.NetworkToHostOrder(reader.ReadInt16());
        
            short usernameLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (reader.BaseStream.Position + usernameLength > reader.BaseStream.Length)
            {
                return null;
            }
            string username = Encoding.UTF8.GetString(reader.ReadBytes(usernameLength));
            
            float xPosition = SocketResponseUtilities.ReadNetworkFloat(reader);
            float yPosition = SocketResponseUtilities.ReadNetworkFloat(reader);
            float rotate = SocketResponseUtilities.ReadNetworkFloat(reader);
            int maxHealth = IPAddress.NetworkToHostOrder(reader.ReadInt32());

            //Tower
            short TowerNumber = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            List<Tower> towers = new List<Tower>();
            for (int i = 0; i < TowerNumber; i++)
            {
                towers.Add(Tower.Deserialize(reader));
            }

            // Burg
            short burgIDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            if (reader.BaseStream.Position + burgIDLength > reader.BaseStream.Length)
            {
                return null;
            }
            string burgID = Encoding.UTF8.GetString(reader.ReadBytes(burgIDLength));
            
            float xBurg = SocketResponseUtilities.ReadNetworkFloat(reader);
            float zBurg = SocketResponseUtilities.ReadNetworkFloat(reader);
            float yBurgRotate = SocketResponseUtilities.ReadNetworkFloat(reader);

            return new SocketLoadPlayerResponse
            {
                Slot = slot,
                ID = id,
                ChampionType = championType,
                Username = username,
                XPosition = xPosition,
                ZPosition = yPosition,
                YRotate = rotate,
                MaxHealth = maxHealth,
                Towers = towers,
                BurgID = burgID,
                XBurgPosition = xBurg,
                ZBurgPosition = zBurg,
                YBurgRotate = yBurgRotate,
            };
        }
    }
    
    public short MapID { get; set; }
    public int TowerHP { get; set; }
    public int BurgHP { get; set; }
    public List<SocketLoadPlayerResponse> Players { get; set; }
    
    //2 bytes for mapID,
    //4 * 2 bytes for tower health and burg health
    //2 bytes for player list length
    private static readonly int MinimumRequireByte = 2 + 4 * 2 + 2;
    
    public static SocketLoadMapResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {   
            short mapID = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            
            int towerHP = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            int burgHP = IPAddress.NetworkToHostOrder(reader.ReadInt32());

            short playerNumbers = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            int playerMinimumRequireByte = SocketLoadPlayerResponse.MinimumRequireByte;
            
            if (ms.Position + playerNumbers * playerMinimumRequireByte > ms.Length)
            {
                return null;
            }

            List<SocketLoadPlayerResponse> players = new List<SocketLoadPlayerResponse>();
            for (int i = 0; i < playerNumbers; i++)
            {
                players.Add(SocketLoadPlayerResponse.Deserialize(reader));
            }

            return new SocketLoadMapResponse
            {
                MapID = mapID,
                BurgHP = burgHP,
                TowerHP = towerHP,
                Players = players,
            };    
        }
    }
}