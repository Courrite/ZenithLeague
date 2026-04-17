#nullable enable

using System.Threading.Tasks;
using Contracts.Multiplayer.DTOs;

namespace Contracts.Multiplayer;

public interface ILobbyService
{
    Task<Lobby[]> GetLobbiesAsync();
    Task<Lobby?> GetLobbyAsync(string lobbyId);
    Task<Lobby?> CreateLobbyAsync(CreateLobbyRequest request);
    Task<JoinLobbyResult> JoinLobbyAsync(string lobbyId, string? password = null);
    Task<bool> LeaveLobbyAsync(string lobbyId);
} 