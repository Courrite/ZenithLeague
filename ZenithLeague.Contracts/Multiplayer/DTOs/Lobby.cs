namespace Contracts.Multiplayer.DTOs;

public class Lobby
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string HostId { get; set; } = null!;
    public bool IsPrivate { get; set; }
    public int MaxPlayers { get; set; }
    public Player[] Players { get; set; } = null!;
}