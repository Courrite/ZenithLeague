namespace Contracts.Multiplayer.DTOs;

public enum JoinLobbyError
{
    None,
    LobbyFull,
    IncorrectPassword,
    UnknownLobby,
    InternalError
}