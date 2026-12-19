using System.Numerics;

namespace ZenithLeague.Contracts.Network.Packets;

public record FastState(Vector2 Pos) : IPacket;
public record SlowState(string Room) : IPacket;