namespace Client.Core;

public class LocalPlayer
{
    public int Id { get; set; } = -1;
    public string Name { get; set; } = null!;

    public int Elo { get; set; } = 0;

    public void Initialize(Contracts.Multiplayer.DTOs.Player player, int elo)
    {
        Id = player.Id;
        Name = player.Name;
        Elo = elo;
    }

    public void InitializeMock()
    {
        Id = -1;
        Name = "TwentyCharactersOnly";
        Elo = 1200;
    }
}