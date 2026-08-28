using System;
using System.IO;

public static class SocketResponseUtilities
{
    public static float ReadNetworkFloat(BinaryReader reader)
    {
        byte[] bytes = reader.ReadBytes(4);

        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(bytes);   
        }

        return BitConverter.ToSingle(bytes, 0);
    }  
}