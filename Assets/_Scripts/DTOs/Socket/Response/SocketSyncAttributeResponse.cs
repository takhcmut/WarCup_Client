using System.IO;
using System.Net;
using System.Text;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SocketSyncAttributeResponse
{
    public class SocketMinionCostResponse
    {
        public short MinionType { get; set; }
        public int Cost { get; set; }

        //2 bytes for minion type,
        //4 bytes for cost,
        public static readonly int MinimumRequireByte = 2 + 4;
    
        public static SocketMinionCostResponse Deserialize(BinaryReader reader)
        {
            short type = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            int cost = IPAddress.NetworkToHostOrder(reader.ReadInt32());

            return new SocketMinionCostResponse
            {
                MinionType = type,
                Cost = cost
            };
        }
    }
    
    public int Defense { get; set; }
    public int Attack { get; set; }
    public float MoveSpeed { get; set; }
    public float AttackSpeed { get; set; }
    public float Range { get; set; }
    public int GoldMineDamage { set; get; }
    public float SkillCooldown { get; set; }
    public int InitGold { get; set; }
    public List<SocketMinionCostResponse> MinionCosts { get; set; }
    public Dictionary<short, int> MinionCostDictionary { get; set; } = new Dictionary<short, int>();
    
    
    
    //4 bytes * 2 for defense, attack
    //4 bytes * 5 for move speed, attack speed, attack range, rcs, cooldown
    //4 bytes for init gold
    //2 bytes for minion cost length
    private static readonly int MinimumRequireByte = 4 * 2 +
                                                     4 * 5 +
                                                     4 + 2; 
    
    public static SocketSyncAttributeResponse Deserialize(byte[] data)
    {
        if (data == null || data.Length < MinimumRequireByte)
        {
            return null;
        }
        
        SocketSyncAttributeResponse response = new SocketSyncAttributeResponse();
        
        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8, leaveOpen: true))
        {
            response.Defense = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            response.Attack = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            response.MoveSpeed = SocketResponseUtilities.ReadNetworkFloat(reader);
            response.AttackSpeed = SocketResponseUtilities.ReadNetworkFloat(reader);
            response.Range = SocketResponseUtilities.ReadNetworkFloat(reader);
            response.GoldMineDamage = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            response.SkillCooldown = SocketResponseUtilities.ReadNetworkFloat(reader);
            response.InitGold = IPAddress.NetworkToHostOrder(reader.ReadInt32());
            
            short minionNumbers = IPAddress.NetworkToHostOrder(reader.ReadInt16());
            int minionMinimumRequireByte = SocketMinionCostResponse.MinimumRequireByte;
            
            if (ms.Position + minionNumbers * minionMinimumRequireByte > ms.Length)
            {
                return null;
            }

            List<SocketMinionCostResponse> minions = new List<SocketMinionCostResponse>();
            for (int i = 0; i < minionNumbers; i++)
            {
                minions.Add(SocketMinionCostResponse.Deserialize(reader));
                response.MinionCostDictionary.Add(minions[i].MinionType, minions[i].Cost);
            }
            
            response.MinionCosts = minions;
        }
        
        return response;
    }
}
