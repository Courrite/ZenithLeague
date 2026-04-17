namespace Contracts.Multiplayer.DTOs;

public class CreateLobbyRequest
{
    public string Name { get; set; } = null!;
    public bool IsPrivate { get; set; }
    public int MaxPlayers { get; set; }
}