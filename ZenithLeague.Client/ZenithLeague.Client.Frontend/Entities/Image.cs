using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;

namespace ZenithLeague.Client.Frontend;

public class Image : BaseGui
{
    public Color Color = Color.White;
    public int Rotation = 0;
    public Vector2 Origin = Vector2.Zero;
    public MTexture Texture = Draw.Pixel;
    public Vector2 Size = Vector2.One;

    public Image(Scene scene) : base(scene)
    {
        Name = "Image";
    }

    public override void Render()
    {
        if (!Visible) return;
        Texture.Draw(Position, Origin, Color, Size, Rotation, SpriteEffects.None);
    }
}