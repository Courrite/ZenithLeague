using System;
using System.Numerics;

namespace Celeste.Mod.ZenithLeague;

public class Player
{
    public Guid UUID;
    public Vector2 Position = Vector2.Zero;
    public float Facing = 1.0f;
    public int HairFacing => Facing > 0 ? 1 : -1;
    public string CurrentAnimationId = "idle";
    public int CurrentAnimationFrame = 0;
    public int Area = -1;
    public int Mode = -1;
    public uint HairColor = 0;
}