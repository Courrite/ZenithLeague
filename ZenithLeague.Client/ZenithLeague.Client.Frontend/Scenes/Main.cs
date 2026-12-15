namespace ZenithLeague.Client.Frontend;

using Microsoft.Xna.Framework;
using Monocle;

public class Main : Scene
{
    public Main()
    {
        var renderer = new EverythingRenderer();
        RendererList.Add(renderer);
        Engine.Scene = this;

        var frame = new Image(this)
        {
            Name = "Frame",
            Position = new Vector2(0.0f, 0.0f),
            Size = new Vector2(100f, 100f),
            Origin = new Vector2(0.5f, 0.5f),
        };
        Add(frame);
    }
}