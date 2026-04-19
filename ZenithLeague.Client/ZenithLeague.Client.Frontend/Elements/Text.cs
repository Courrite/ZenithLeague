using System.IO;
using Microsoft.Xna.Framework;
using Monocle;
using Client.Frontend.Core;
using Client.Frontend.Typography;
using System.Collections.Generic;

namespace Client.Frontend.Elements;

public class Text : UIElement
{
    private FontFace _fontFace;
    private string _text = "Placeholder";
    private Color _color = Color.White;
    private Color _outlineColor = Color.Black;
    private int _outlineSize = 0;
    private float _fontSize = 16f;
    private string _fontPath = "Fonts/Arial.ttf";
    private Vector4 _position = Vector4.Zero;
    private List<TextEffect> _effects = [];
    private bool _aliased = false;

    public string Content { get => _text; set { _text = value; Invalidate(); } }
    public bool Aliased
    {
        get => _aliased;
        set
        {
            if (_aliased == value) return;
            _aliased = value;
            ReloadFont();
            Invalidate();
        }
    }
    public Color Color { get => _color; set { _color = value; Invalidate(); } }
    public Color OutlineColor { get => _outlineColor; set { _outlineColor = value; Invalidate(); } }
    public int OutlineSize { get => _outlineSize; set { _outlineSize = value; Invalidate(); } }
    public float FontSize
    {
        get => _fontSize;
        set
        {
            if (_fontSize == value) return;
            _fontSize = value;
            ReloadFont();
            Invalidate();
        }
    }
    public string FontPath
    {
        get => _fontPath;
        set
        {
            if (_fontPath == value) return;
            _fontPath = value;
            ReloadFont();
            Invalidate();
        }
    }
    public Vector4 Position { get => _position; set { _position = value; Invalidate(); } }
    public List<TextEffect> Effects
    {
        get => _effects;
        set { _effects = value; Invalidate(); }
    }

    public Text() : base() { }

    protected override void OnRender()
    {
        _fontFace ??= CreateFont();

        var finalPos = new Vector2(
            _position.X * Engine.Instance.GraphicsDevice.Viewport.Width + _position.Z,
            _position.Y * Engine.Instance.GraphicsDevice.Viewport.Height + _position.W
        );

        _fontFace.DrawText(
            Draw.SpriteBatch,
            _text,
            finalPos,
            _color,
            _outlineColor,
            _outlineSize,
            _effects
        );
    }

    private FontFace CreateFont()
    {
        var fullPath = Path.Combine(FrontendScene.Instance.ModDirectory, _fontPath);
        return new FontFace(File.ReadAllBytes(fullPath), (int)_fontSize, Engine.Instance.GraphicsDevice, _aliased);
    }

    private void ReloadFont()
    {
        _fontFace?.Dispose();
        _fontFace = null;
    }
}