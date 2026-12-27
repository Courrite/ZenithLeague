using System.Numerics;

namespace ZenithLeague.Contracts.Network.Packets;

public record FastState(float X, float Y, bool FacingLeft, string Animation, int CurrentAnimationFrame) : IPacket;
public record SlowState(int AreaId, int Mode) : IPacket;