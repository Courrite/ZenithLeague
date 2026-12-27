using System;
using System.Numerics;

namespace Celeste.Mod.ZenithLeague;

public class Player
{
    public Guid UUID;
    public Vector2 Position = Vector2.Zero;
    public bool FacingLeft = false;
    public string CurrentAnimationId = "idle";
    public int CurrentAnimationFrame = 0;
    public int Area;
    public int Mode;
}