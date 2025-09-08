using Exceptions;
using System.Net;
using System.Net.Sockets;
using Model;
using Utils;

internal class Protohackers
{
    static readonly object _clientsLock = new();
    static List<Problem3Client> _clientList = new();
    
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
        string prompt = "Welcome to budgetchat! What shall I call you?";

        await using var stream = client.GetStream();
        await SocketStuff.WriteString(stream, prompt);
        string name = String.Empty;
        Guid guid = Guid.NewGuid();
        try
        {
            name = await SocketStuff.ReadString(stream);
        } catch (Exception)
        {
            return;
        }

        if (!IsNameValid(name))
        {
            Console.WriteLine($"Invalid name {name}");
            client.Close();
            return;
        }
        Console.WriteLine($"{name} joined the room");

        var model = new Problem3Client
        {
            Name = name,
            Stream = stream,
            Id = guid
        };
        
        await Broadcast($"* {name} has entered the room", model);

        string currentUsers = "* The room contains: ";
        lock (_clientsLock)
        {
            foreach (var user in _clientList)
            {
                currentUsers += $"{user.Name}, ";
            }
        }
        if (currentUsers.EndsWith(", "))
        {
            currentUsers = currentUsers.Substring(0, currentUsers.Length - 2);
        }

        Console.WriteLine($"sending to {name}: \"{currentUsers}\"");
        await SocketStuff.WriteString(stream, currentUsers);
        
        lock (_clientsLock)
        {
            _clientList.Add(model);
        }

        while (true)
        {
            try
            {
                string message = await SocketStuff.ReadString(stream);
                await Broadcast($"[{name}] {message}", model);
            }
            catch (Exception e)
            {
                Console.WriteLine($"{name} disconnected");
                string message = $"* {name} has left the room";
                await Broadcast(message, model);
                client.Close();
                lock (_clientsLock)
                {
                    _clientList.Remove(model);
                }

                break;
            }
        }
    }

    private static async Task Broadcast(string message, Problem3Client sender)
    {
        if (String.IsNullOrEmpty(message))
            return;
        List<Problem3Client> snapshot;
        lock (_clientsLock)
        {
            snapshot = _clientList.ToList();
        }

        foreach (var client in snapshot)
        {
            if (client.Id != sender.Id)
            {
                Console.WriteLine($"sending from {sender.Name} to {client.Name}: \"{message}\"");
                await SocketStuff.WriteString(client.Stream, message);
            }
        }
    }

    private static bool IsNameValid(string name)
    {
        return !string.IsNullOrEmpty(name) && name.All(char.IsLetterOrDigit);
    }
}
