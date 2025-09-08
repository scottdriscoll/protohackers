using Exceptions;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Model;
using Utils;

internal class Protohackers
{
    static readonly object _clientsLock = new();
    static List<Problem3Client> _clientList = new();
    
    static async Task Main()
    {
        const int port = 12222;
        
        using var udp = new UdpClient(port);

        string version = "My App 1.0.1";
        var dictionary = new Dictionary<string, string>();
        dictionary["version"] = version;

        while (true)
        {
            var result = await udp.ReceiveAsync();
            string message = Encoding.UTF8.GetString(result.Buffer);
            if (message.Contains("="))
            {
                var parts = message.Split(new[] { '=' }, 2);
                if (parts[0] == "version")
                    continue;
                dictionary[parts[0]] = parts[1];
            }
            else
            {
                string response = $"{message}=";
                if (dictionary.TryGetValue(message, out string value))
                {
                    response += value;
                } 
                
                byte[] data = Encoding.UTF8.GetBytes(response);
                await udp.SendAsync(data, data.Length, result.RemoteEndPoint);
            }
        }
        
        /*
        var listener = new TcpListener(IPAddress.Any, port);

        listener.Start();
        Console.WriteLine($"Listening on 0.0.0.0:{port}...");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            _ = HandleClient(client);
        }
        */
    }

    private static async Task HandleClient(TcpClient client)
    {

    }
}
