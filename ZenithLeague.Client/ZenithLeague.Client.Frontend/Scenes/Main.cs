namespace ZenithLeague.Client.Frontend;

using Microsoft.Xna.Framework;
using System;
using Monocle;
using Celeste;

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

        var text = new Text(this)
        {
            Name = "Text",
            Content="i love monocle, thank you maddy thorson",
            Position = new Vector2(0.0f, 100.0f),
            Size = new Vector2(0.4f, 0.4f),
            Origin = new Vector2(0, 0),
            PixelFont = Fonts.Load("PMingLiU"),
        };
        foreach (var font in Fonts.loadedFonts)
        {
            Console.WriteLine($"Loaded font: {font.Key}");
        }
        Add(frame);
        Add(text);
    }
}