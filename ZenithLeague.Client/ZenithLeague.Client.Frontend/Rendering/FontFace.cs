using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StbTrueTypeSharp;

namespace Client.Frontend.Rendering;

public unsafe class FontFace : IDisposable
{
    private readonly StbTrueType.stbtt_fontinfo _fontInfo;
    private readonly FontAtlas _atlas;
    private readonly Dictionary<char, GlyphInfo> _cache = [];
    private readonly float _scale;

    public int FontSize { get; }
    public bool Aliased { get; } = false;

    public FontFace(byte[] ttfData, int fontSize, GraphicsDevice device)
    {
        FontSize = fontSize;

        _fontInfo = new StbTrueType.stbtt_fontinfo();
        fixed (byte* ptr = ttfData)
            StbTrueType.stbtt_InitFont(_fontInfo, ptr, 0);

        _scale = StbTrueType.stbtt_ScaleForPixelHeight(_fontInfo, fontSize);
        _atlas = new FontAtlas(device, 1024, 1024);
    }

    public GlyphInfo GetGlyph(char c)
    {
        if (_cache.TryGetValue(c, out var cached))
            return cached;

        int advance, lsb;
        StbTrueType.stbtt_GetCodepointHMetrics(_fontInfo, c, &advance, &lsb);

        int x0, y0, x1, y1;
        StbTrueType.stbtt_GetCodepointBitmapBox(_fontInfo, c, _scale, _scale, &x0, &y0, &x1, &y1);

        int glyphWidth = x1 - x0;
        int glyphHeight = y1 - y0;

        var bitmap = new byte[glyphWidth * glyphHeight];
        fixed (byte* ptr = bitmap)
            StbTrueType.stbtt_MakeCodepointBitmap(_fontInfo, ptr, glyphWidth, glyphHeight, glyphWidth, _scale, _scale, c);

        if (Aliased)
        {
            for (int i = 0; i < bitmap.Length; i++)
                bitmap[i] = bitmap[i] >= 127 ? (byte)255 : (byte)0;
        }

        _atlas.TryPack(bitmap, glyphWidth, glyphHeight, out int atlasX, out int atlasY);

        var glyph = new GlyphInfo
        {
            AtlasX = atlasX,
            AtlasY = atlasY,
            Width = glyphWidth,
            Height = glyphHeight,
            Advance = (int)(advance * _scale),
            BearingX = x0,
            BearingY = y0
        };

        _cache[c] = glyph;
        return glyph;
    }

    public void DrawText(SpriteBatch sb, string text, Vector2 position, Color color, Color outlineColor, int outlineSize = 0)
    {
        if (outlineSize > 0)
            DrawTextInternal(sb, text, position, outlineColor, outlineSize);

        DrawTextInternal(sb, text, position, color, 0);
    }

    private void DrawTextInternal(SpriteBatch sb, string text, Vector2 position, Color color, int outlineSize)
    {
        float cursorX = position.X;

        foreach (var c in text)
        {
            if (c == ' ')
            {
                cursorX += FontSize * 0.25f;
                continue;
            }

            var glyph = GetGlyph(c);
            if (glyph.Width == 0 || glyph.Height == 0)
            {
                cursorX += glyph.Advance;
                continue;
            }

            var src = new Rectangle(glyph.AtlasX, glyph.AtlasY, glyph.Width, glyph.Height);

            if (outlineSize > 0)
            {
                for (int dx = -outlineSize; dx <= outlineSize; dx++)
                    for (int dy = -outlineSize; dy <= outlineSize; dy++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        sb.Draw(_atlas.Texture,
                            new Rectangle((int)(cursorX + glyph.BearingX + dx), (int)(position.Y + glyph.BearingY + dy), glyph.Width, glyph.Height),
                            src, color);
                    }
            }
            else
            {
                sb.Draw(_atlas.Texture,
                    new Rectangle((int)(cursorX + glyph.BearingX), (int)(position.Y + glyph.BearingY), glyph.Width, glyph.Height),
                    src, color);
            }

            cursorX += glyph.Advance;
        }
    }

    public void Dispose()
    {
        _atlas.Dispose();
        GC.SuppressFinalize(this);
    }
}