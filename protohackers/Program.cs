using System.ComponentModel.DataAnnotations;
using Dto;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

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
        await using var stream = client.GetStream();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        while (true)
        {
            var line = await ReadLineAsync(stream);
            var dto = JsonSerializer.Deserialize<Problem1RequestDto>(line, options);
            Console.WriteLine(line);

            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();
            var response = new Problem1ResponseDto();

            bool isValid = Validator.TryValidateObject(dto, context, results, validateAllProperties: true) && dto.Number != null;

            if (isValid && dto.Method == "isPrime")
            {
                response.method = "isPrime";
                response.prime = IsPrime(dto.Number ?? 0);
            }

            string json = JsonSerializer.Serialize(response) + '\n';
            Console.WriteLine(json);
            byte[] data = Encoding.UTF8.GetBytes(json);
            await stream.WriteAsync(data, 0, data.Length);

            if (!isValid)
                break;
        }

        client.Close();
    }

    private static bool IsPrime(double number) {
        if (number <= 1 || number % 1 != 0)
            return false;

        for (int i = 2; i <= Math.Sqrt(number); i++) {
            if (number % i == 0)
                return false;
        }

        return true;
    }

    public static async Task<string> ReadLineAsync(Stream stream)
    {
        var buffer = new byte[1];
        var sb = new StringBuilder();

        while (true)
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, 1);
            if (bytesRead == 0) break;

            char c = (char)buffer[0];
            if (c == '\n') break;

            sb.Append(c);
        }

        return sb.ToString();
    }
}
