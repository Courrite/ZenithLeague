using System;
using System.Numerics;

namespace ZenithLeague.Contracts.Network.Packets;

public record FastStateUpdate(string Guid, float X, float Y) : IPacket;
public record SlowStateUpdate(string Guid, int AreaId, int Mode) : IPacket;
public record Linked(string Guid, bool you) : IPacket;