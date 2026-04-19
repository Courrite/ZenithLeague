using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Client.Frontend.Typography;

public abstract class TextEffect
{
    // Called per character during draw
    public abstract void Apply(ref DrawCharContext ctx);
}

public struct DrawCharContext
{
    public SpriteBatch SpriteBatch;
    public Texture2D Atlas;
    public GlyphInfo Glyph;
    public char Character;
    public float CursorX;
    public float BaseY;
    public float NormalizedX; // 0-1 position across text
    public Color Color;
    public int PixelScale;
    public FontFace Face;
}
