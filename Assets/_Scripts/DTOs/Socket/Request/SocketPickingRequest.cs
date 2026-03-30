using System;
using System.IO;
using System.Net;
using System.Text;

public class SocketPickingRequest
{
    public short ChampionID { get; set; }
    
    public static byte[] Serialize(SocketPickingRequest socketPickingRequest)
    {
        byte[] championIDBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((int)socketPickingRequest.ChampionID));
        
        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(championIDBytes);
        
            writer.Flush();
            return ms.ToArray();
        }
    }
}