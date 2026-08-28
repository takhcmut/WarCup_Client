using System;
using System.IO;
using System.Net;
using System.Text;

public static class SocketRequestUtilities
{
    public static byte[] SerializeFloatData(float value)
    {
        byte[] bytes = BitConverter.GetBytes(value);
        
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(bytes);
        }

        return bytes;
    }
}