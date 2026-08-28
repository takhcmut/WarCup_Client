using System;
using System.IO;
using System.Net;
using System.Text;

public class SocketPositionRequest
{
    public string ID { get; set; }
    public float PosX { get; set; }
    public float PosZ { get; set; }
    public long TimeStamp { get; set; }

    public static byte[] Serialize(SocketPositionRequest request)
    {
        byte[] IDBytes = Encoding.UTF8.GetBytes(request.ID ?? "");
        byte[] targetXBytes = SocketRequestUtilities.SerializeFloatData(request.PosX);
        byte[] targetZBytes = SocketRequestUtilities.SerializeFloatData(request.PosZ);
        byte[] timeStampBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(request.TimeStamp));
       

        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(IPAddress.HostToNetworkOrder((short)IDBytes.Length));
            writer.Write(IDBytes);
            
            writer.Write(targetXBytes);
            writer.Write(targetZBytes);
            writer.Write(timeStampBytes);

            writer.Flush();
            return ms.ToArray();
        }
    }
}