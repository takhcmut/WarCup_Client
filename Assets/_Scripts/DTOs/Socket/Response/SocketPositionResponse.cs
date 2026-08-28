using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;


public class SocketPositionResponse
{
    public class State
    {
        public string ID { get; set; }//2
        public float TargetX { get; set; } //4 
        public float TargetZ { get; set; } //4
        public float Speed { get; set; } //4
    }

    public List<State> Objects = new List<State>();
    public long Timestamp { get; set; } //8

    public static SocketPositionResponse Deserialize(byte[] data)
    {
        var response = new SocketPositionResponse();

        using (var ms = new MemoryStream(data))
        using (var reader = new BinaryReader(ms))
        {
            short numberOfPlayers = IPAddress.NetworkToHostOrder(reader.ReadInt16());

            for (int i = 0; i < numberOfPlayers; i++)
            {
                short IDLength = IPAddress.NetworkToHostOrder(reader.ReadInt16());
                
                if (ms.Position + IDLength > ms.Length)
                {
                    return null;
                }
                
                string id = Encoding.UTF8.GetString(reader.ReadBytes(IDLength));   
                
                var state = new State
                {
                    ID = id,
                    TargetX = SocketResponseUtilities.ReadNetworkFloat(reader), // read 4 bytes
                    TargetZ = SocketResponseUtilities.ReadNetworkFloat(reader), // read 4 bytes
                    Speed = SocketResponseUtilities.ReadNetworkFloat(reader)    // read 4 bytes
                };
                
                response.Objects.Add(state);
            }
            
            response.Timestamp = IPAddress.NetworkToHostOrder(reader.ReadInt64()); // read 8 bytes
        }

        return response;
    }
}
