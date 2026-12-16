using Microsoft.Xna.Framework;
using Celeste;
using Monocle;

namespace ZenithLeague.Client.Frontend;

public class Text : BaseGui
{
    public Color Color = Color.White;
    public int Rotation = 0;
    public Vector2 Origin = Vector2.Zero;
    public string Content = "Hello, World!";
    public Vector2 Size = Vector2.One;
    public PixelFont PixelFont = ActiveFont.Font;

    public Text(Scene scene) : base(scene)
    {
        Name = "Text";
    }

    public override void Render()
    {
        if (!Visible) return;

        PixelFont.Draw(64, Content, Position, Origin, Size, Color);
    }
}