using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;
using MonoMod.RuntimeDetour;

namespace ZenithLeague.Client.Frontend;

public class Button : Image
{
    public event EventHandler OnClick;

    public Button(Scene scene) : base(scene)
    {
        Name = "Button";
    }

    public void Click()
    {
        OnClick.Invoke(this, null);
    }

    public override void Update()
    {
        if (!Visible) return;


    }

    public override void Render()
    {
        if (!Visible) return;
        Texture.Draw(Position, Origin, Color, Size, Rotation, SpriteEffects.None);
    }
}