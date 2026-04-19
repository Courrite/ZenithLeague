using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StbTrueTypeSharp;

namespace Client.Frontend.Typography;

public unsafe class FontFace : IDisposable
{
    private readonly Dictionary<int, FontFace> _scaledFaces = [];
    private readonly Dictionary<char, GlyphInfo> _cache = [];
    private readonly StbTrueType.stbtt_fontinfo _fontInfo;
    private readonly FontAtlas _atlas;
    private readonly byte[] _ttfData;
    private readonly float _scale;
    private readonly GraphicsDevice _device;

    public int FontSize { get; }
    public bool Aliased { get; } = false;
    public Texture2D Atlas => _atlas.Texture;

    public FontFace(byte[] ttfData, int fontSize, GraphicsDevice device, bool aliased = false)
    {
        FontSize = fontSize;
        _device = device;
        _ttfData = ttfData;
        Aliased = aliased;

        _fontInfo = new StbTrueType.stbtt_fontinfo();
        fixed (byte* ptr = ttfData)
            StbTrueType.stbtt_InitFont(_fontInfo, ptr, 0);

        _scale = StbTrueType.stbtt_ScaleForPixelHeight(_fontInfo, fontSize);
        _atlas = new FontAtlas(_device, 1024, 1024);
    }

    public FontFace GetAtPixelScale(int pixelScale)
    {
        if (pixelScale <= 1) return this;
        if (_scaledFaces.TryGetValue(pixelScale, out var face))
            return face;
        face = new FontFace(_ttfData, Math.Max(1, FontSize / pixelScale), _device);
        _scaledFaces[pixelScale] = face;
        return face;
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

    public void DrawText(SpriteBatch sb, string text, Vector2 position, Color color, Color outlineColor, int outlineSize = 0, List<TextEffect> effects = null)
    {
        float totalWidth = 0f;
        foreach (var c in text)
            totalWidth += c == ' ' ? FontSize * 0.25f : GetGlyph(c).Advance;

        if (outlineSize > 0)
            DrawTextInternal(sb, text, position, outlineColor, outlineSize, totalWidth, effects);

        DrawTextInternal(sb, text, position, color, 0, totalWidth, effects);
    }

    private void DrawTextInternal(SpriteBatch sb, string text, Vector2 position, Color color, int outlineSize, float totalWidth, List<TextEffect> effects = null)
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

            var ctx = new DrawCharContext
            {
                SpriteBatch = sb,
                Glyph = glyph,
                Character = c,
                CursorX = cursorX,
                BaseY = position.Y,
                NormalizedX = totalWidth > 0f ? (cursorX - position.X) / totalWidth : 0f,
                Color = color,
                PixelScale = 1,
                Face = this
            };

            if (effects != null)
                foreach (var effect in effects)
                    effect.Apply(ref ctx);

            var src = new Rectangle(ctx.Glyph.AtlasX, ctx.Glyph.AtlasY, ctx.Glyph.Width, ctx.Glyph.Height);
            int drawW = ctx.Glyph.Width * ctx.PixelScale;
            int drawH = ctx.Glyph.Height * ctx.PixelScale;
            int drawBX = ctx.Glyph.BearingX * ctx.PixelScale;
            int drawBY = ctx.Glyph.BearingY * ctx.PixelScale;

            if (outlineSize > 0)
            {
                for (int dx = -outlineSize; dx <= outlineSize; dx++)
                    for (int dy = -outlineSize; dy <= outlineSize; dy++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        sb.Draw(ctx.Face.Atlas,
                            new Rectangle((int)(ctx.CursorX + drawBX + dx), (int)(ctx.BaseY + drawBY + dy), drawW, drawH),
                            src, ctx.Color);
                    }
            }
            else
            {
                sb.Draw(ctx.Face.Atlas,
                    new Rectangle((int)(ctx.CursorX + drawBX), (int)(ctx.BaseY + drawBY), drawW, drawH),
                    src, ctx.Color);
            }

            cursorX += ctx.Glyph.Advance * ctx.PixelScale;
        }
    }

    public void Dispose()
    {
        _atlas.Dispose();
        foreach (var face in _scaledFaces.Values)
            face.Dispose();
        _scaledFaces.Clear();
        GC.SuppressFinalize(this);
    }
}