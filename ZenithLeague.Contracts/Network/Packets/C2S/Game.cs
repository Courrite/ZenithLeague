using System.Numerics;

namespace ZenithLeague.Contracts.Network.Packets;

public record FastState(float X, float Y, float Facing, string Animation, int CurrentAnimationFrame, int HairFacing, uint HairColor) : IPacket;
public record SlowState(int AreaId, int Mode) : IPacket;