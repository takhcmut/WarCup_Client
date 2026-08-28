using System;
using System.IO;
using System.Net;
using System.Text;

public class SocketAttachRequest
{
    public string AttackerID { get; set; }
    public string TargertID { get; set; }
    public long TimeStamp { get; set; }
    
    public static byte[] Serialize(SocketAttachRequest request)
    {
        byte[] attackerIDBytes = Encoding.UTF8.GetBytes(request.AttackerID ?? "");
        byte[] targetIDBytes = Encoding.UTF8.GetBytes(request.TargertID ?? "");
        byte[] timeStampBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(request.TimeStamp));
       

        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(IPAddress.HostToNetworkOrder((short)attackerIDBytes.Length));
            writer.Write(attackerIDBytes);
            
            writer.Write(IPAddress.HostToNetworkOrder((short)targetIDBytes.Length));
            writer.Write(targetIDBytes);
            
            writer.Write(timeStampBytes); 

            writer.Flush();
            return ms.ToArray();
        }
    }
}