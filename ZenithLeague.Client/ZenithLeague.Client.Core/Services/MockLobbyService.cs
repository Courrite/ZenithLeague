#nullable enable

using System.Threading.Tasks;
using Contracts.Multiplayer;
using Contracts.Multiplayer.DTOs;

namespace Client.Core.Services;

public class MockLobbyService : ILobbyService
{
    private readonly Lobby _mockLobby = new()
    {
        Id = "mock-1",
        Name = "Mock Lobby",
        HostId = "1",
        IsPrivate = false,
        MaxPlayers = 4,
        Players = [
            new Player { Id = 1, Name = "Player1" },
            new Player { Id = 2, Name = "Player2" }
        ]
    };

    public Task<Lobby[]> GetLobbiesAsync() =>
        Task.FromResult(new[] { _mockLobby });

    public Task<Lobby?> GetLobbyAsync(string lobbyId) =>
        Task.FromResult<Lobby?>(_mockLobby);

    public Task<Lobby?> CreateLobbyAsync(CreateLobbyRequest request) =>
        Task.FromResult<Lobby?>(_mockLobby);

    public Task<JoinLobbyResult> JoinLobbyAsync(string lobbyId, string? password = null) =>
        Task.FromResult(new JoinLobbyResult { Lobby = _mockLobby });

    public Task<bool> LeaveLobbyAsync(string lobbyId) =>
        Task.FromResult(true);
}