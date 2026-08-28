using System;
using System.IO;
using System.Net;
using System.Text;
using Unity.Cinemachine;
using UnityEngine;

public class SocketCastSkillRequest
{
    public string AttackerID { get; set; }
    public float XPos { get; set; }
    public float ZPos {get; set;}
    
    public long Timestamp { get; set; }
    
    public static byte[] Serialize(SocketCastSkillRequest request)
    {
        byte[] attackerIDBytes = Encoding.UTF8.GetBytes(request.AttackerID ?? "");
        byte[] targetXDirectBytes = SocketRequestUtilities.SerializeFloatData(request.XPos);
        byte[] targetZDirectBytes = SocketRequestUtilities.SerializeFloatData(request.ZPos);
        byte[] timeStampBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(request.Timestamp));
        
        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(IPAddress.HostToNetworkOrder((short)attackerIDBytes.Length));
            writer.Write(attackerIDBytes);
            
            writer.Write(targetXDirectBytes);
            writer.Write(targetZDirectBytes);
            writer.Write(timeStampBytes);

            writer.Flush();
            return ms.ToArray();
        }
    }
}
