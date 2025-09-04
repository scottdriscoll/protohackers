using System.Net;
using System.Net.Sockets;

internal class Protohackers
{
    static async Task Main()
    {
        const int port = 12222;
        var listener = new TcpListener(IPAddress.Any, port);

        listener.Start();
        Console.WriteLine($"Listening on 0.0.0.0:{port}...");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            _ = HandleClient(client);
        }
    }

    private static async Task HandleClient(TcpClient client)
    {
        using var stream = client.GetStream();
        var buffer = new byte[4096];

        int bytesRead;
        while ((bytesRead = await stream.ReadAsync(buffer)) > 0)
        {
            await stream.WriteAsync(buffer, 0, bytesRead);
        }
        client.Close();
    }
}
