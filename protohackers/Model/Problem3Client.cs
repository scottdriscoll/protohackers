using System.Net.Sockets;

namespace Model;

public class Problem3Client
{
    public string Name { get; set; } = string.Empty;
    public NetworkStream Stream { get; set; }
    public Guid Id { get; set; } = Guid.Empty;
}