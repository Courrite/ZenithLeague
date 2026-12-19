namespace ZenithLeague.Contracts.Network.Packets;

public record Queue(int elo) : IPacket;