#nullable enable

namespace Contracts.Multiplayer.DTOs;

public class JoinLobbyResult {
    public bool Success { get; set; }
    public Lobby? Lobby { get; set; }
    public JoinLobbyError Error { get; set; }
}