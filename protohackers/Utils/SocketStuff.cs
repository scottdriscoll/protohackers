using Exceptions;
using System.Text;

namespace Utils;

public class SocketStuff
{
    public static async Task<string> ReadString(Stream stream)
    {
        var buffer = new byte[1];
        var sb = new StringBuilder();

        while (true)
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, 1);
            if (bytesRead == 0)
                throw new ClientDisconnectedException();
            
            char c = (char)buffer[0];
            if (c == '\n')
                break;
            if (c != '\r')
                sb.Append(c);
        }

        return sb.ToString();
    }
    
    public static async Task WriteString(Stream stream, string value)
    {
        byte[] data = Encoding.UTF8.GetBytes(value + '\n');
        try
        {
            await stream.WriteAsync(data, 0, data.Length);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}