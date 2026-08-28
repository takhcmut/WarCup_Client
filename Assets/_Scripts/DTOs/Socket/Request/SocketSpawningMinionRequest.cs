using System;
using System.IO;
using System.Net;
using System.Text;

public class SocketSpawningMinionRequest
{
    public short MinionType {get; set;}
    public short OwnerSlot { get; set; }
    public bool IsAttack { get; set; }
    public long TimeStamp { get; set; }
    
    public static byte[] Serialize(SocketSpawningMinionRequest request)
    {
        byte[] minionIDBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(request.MinionType));
        byte[] slotBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(request.OwnerSlot));
        byte[] isAttackBytes = BitConverter.GetBytes(request.IsAttack);
        byte[] timeStampBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(request.TimeStamp));
        
        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(minionIDBytes);
            writer.Write(slotBytes);
            writer.Write(isAttackBytes);
            writer.Write(timeStampBytes);
            writer.Flush();
            return ms.ToArray();
        }
    }
}