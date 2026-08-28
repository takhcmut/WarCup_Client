using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
public class SocketMinionPositionRequest
{
    public List <string> listMinionID;
    public float X { get; set; }
    public float Z { get; set; }
    public long TimeStamp { get; set; }
    
    public static byte[] Serialize(SocketMinionPositionRequest request)
    {   
        byte [] numberOfMinionsBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)request.listMinionID.Count));
        byte [] xBytes = SocketRequestUtilities.SerializeFloatData(request.X);
        byte [] zBytes = SocketRequestUtilities.SerializeFloatData(request.Z);
        byte[] timeStampBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(request.TimeStamp));
       

        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(numberOfMinionsBytes);
            foreach (var minionID in request.listMinionID)
            {
                byte[] minionIDBytes = Encoding.UTF8.GetBytes(minionID ?? "");
                writer.Write(IPAddress.HostToNetworkOrder((short)minionIDBytes.Length));
                writer.Write(minionIDBytes);
            }        
            writer.Write(xBytes);
            writer.Write(zBytes);
            writer.Write(timeStampBytes); 

            writer.Flush();
            return ms.ToArray();
        }
    }
}