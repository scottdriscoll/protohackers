using System.Buffers.Binary;
using Dto;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

internal class Protohackers
{
    static async Task Main()
    {
        const int port = 12222;
        var listener = new TcpListener(IPAddress.Any, port);

        listener.Start();
        Console.WriteLine($"Listening on 0.0.0.0:{port}...");

        int clientNumber = 0;

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            _ = HandleClient(client, clientNumber++);
        }
    }

    private static async Task HandleClient(TcpClient client, int clientNumber)
    {
        Console.WriteLine($"Client {clientNumber} connected.");
        await using var stream = client.GetStream();
        int Q = 0;

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        
        var list = new List<Problem2RequestDto>();

        while (true)
        {
            var dto = await ReadRequestAsync(stream);
//            Console.WriteLine(dto.Letter + " " + dto.Number1 + " " + dto.Number2);

            if (dto.Letter == 'I')
            {
                list.Add(dto);
            }
            else if (dto.Letter == 'Q')
            {
                Q++;
                Console.WriteLine($"********************************** {clientNumber} {Q} *************************");
                var query = list.Where(x => x.Number1 >= dto.Number1 && x.Number1 <= dto.Number2);
                var count = query.Count();
                double mean = count > 0 
                    ? query.Sum(x => (long)x.Number2) / (double)count 
                    : 0;
                Console.WriteLine(mean);

                var buffer = new byte[4];
                BinaryPrimitives.WriteInt32BigEndian(buffer, Convert.ToInt32(mean));
                await stream.WriteAsync(buffer, 0, buffer.Length);
            }
        }

        client.Close();
    }

    public static async Task<Problem2RequestDto?> ReadRequestAsync(Stream stream)
    {
        var buffer = new byte[9];
        int totalRead = 0;

        while (totalRead < buffer.Length)
        {
            int read = await stream.ReadAsync(buffer, totalRead, buffer.Length - totalRead);
            if (read == 0)
            {
                return null;
            }
            totalRead += read;
        }

        var dto = new Problem2RequestDto
        {
            Letter = (char)buffer[0],
            Number1 = BinaryPrimitives.ReadInt32BigEndian(buffer.AsSpan(1, 4)),
            Number2 = BinaryPrimitives.ReadInt32BigEndian(buffer.AsSpan(5, 4))
        };

        return dto;
    }
}
