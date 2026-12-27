using System;
using System.Numerics;

namespace ZenithLeague.Contracts.Network.Packets;

public record FastStateUpdate(string Guid, float X, float Y, float Facing, string Animation, int CurrentAnimationFrame, int HairFacing, uint HairColor) : IPacket;
public record SlowStateUpdate(string Guid, int AreaId, int Mode) : IPacket;
public record Linked(string Guid, bool you, int AreaId, int Mode) : IPacket;