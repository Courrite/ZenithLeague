using System;
using System.Numerics;

namespace ZenithLeague.Server.Game;

public class Player
{
    public Guid UUID;
    public Vector2 Position = Vector2.Zero;
    public int Area;
    public int Mode;
}