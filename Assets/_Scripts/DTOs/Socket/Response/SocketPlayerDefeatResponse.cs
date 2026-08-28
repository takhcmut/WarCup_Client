using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;


public class SocketPlayerDefeatResponse
{   
    //List entities need to be removed from the game
    public List<string> IDs = new List<string>();
    
    public static SocketPlayerDefeatResponse Deserialize(byte[] data)
    {
        var response = new SocketPlayerDefeatResponse();

        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms, Encoding.UTF8))
        {
            short numberOfEntities = IPAddress.NetworkToHostOrder(reader.ReadInt16());

            for (int i = 0; i < numberOfEntities; i++)
            {
                short IDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
                
                if (ms.Position + IDLength > ms.Length)
                {
                    return null;
                }
                
                string id = Encoding.UTF8.GetString(reader.ReadBytes(IDLength));
                
                response.IDs.Add(id);
            }
        }
        return response;
    }
}
