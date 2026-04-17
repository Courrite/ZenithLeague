using System;
using Celeste.Mod;
using Client.Frontend.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;

namespace Client.Frontend.Elements;

public class Image() : UIElement
{
    private Texture2D _texture = null;
    private Color _color = Color.White;
    private Vector4 _size = new(0, 0, 100, 100);
    private Vector4 _position = Vector4.Zero;
    private Vector2 _origin = Vector2.Zero;
    private Vector2 _sourceOffset = Vector2.Zero;
    private Vector2 _sourceSize = Vector2.Zero;
    private float _rotation = 0.0f;
    private float _layerDepth = 0.0f;

    public Color Color
    {
        get => _color;
        set
        {
            if (_color == value) return;
            _color = value;
            Invalidate();
        }
    }

    public Vector4 Size
    {
        get => _size;
        set
        {
            if (_size == value) return;
            _size = value;
            Invalidate();
        }
    }

    public Vector4 Position
    {
        get => _position;
        set
        {
            if (_position == value) return;
            _position = value;
            Invalidate();
        }
    }

    public Vector2 Origin
    {
        get => _origin;
        set
        {
            if (_origin == value) return;
            _origin = value;
            Invalidate();
        }
    }

    public Vector2 SourceOffset
    {
        get => _sourceOffset;
        set
        {
            if (_sourceOffset == value) return;
            _sourceOffset = value;
            Invalidate();
        }
    }

    public Vector2 SourceSize
    {
        get => _sourceSize;
        set
        {
            if (_sourceSize == value) return;
            _sourceSize = value;
            Invalidate();
        }
    }

    public float Rotation
    {
        get => _rotation;
        set
        {
            if (Math.Abs(_rotation - value) < 0.0001f) return;
            _rotation = value;
            Invalidate();
        }
    }

    public float LayerDepth
    {
        get => _layerDepth;
        set
        {
            if (_layerDepth == value) return;
            _layerDepth = value;
            Invalidate();
        }
    }

    public Texture2D Texture
    {
        get => _texture;
        set
        {
            if (_texture == value) return;
            _texture = value;
            Invalidate();
        }
    }

    protected override void OnRender()
    {
        if (_texture == null) return;

        var finalPos = new Vector2(
            _position.X * Engine.Graphics.GraphicsDevice.Viewport.Width + _position.Z,
            _position.Y * Engine.Graphics.GraphicsDevice.Viewport.Height + _position.W
        );
        var finalSize = new Vector2(
            _size.X * Engine.Graphics.GraphicsDevice.Viewport.Width + _size.Z,
            _size.Y * Engine.Graphics.GraphicsDevice.Viewport.Height + _size.W
        );

        var destRect = new Rectangle(
            (int)finalPos.X,
            (int)finalPos.Y,
            Math.Max(1, (int)finalSize.X),
            Math.Max(1, (int)finalSize.Y)
        );

        Rectangle? sourceRect = null;
        if (_sourceSize != Vector2.Zero)
        {
            sourceRect = new Rectangle(
                (int)_sourceOffset.X,
                (int)_sourceOffset.Y,
                (int)_sourceSize.X,
                (int)_sourceSize.Y
            );
        }

        Draw.SpriteBatch.Draw(
            _texture,
            destRect,
            sourceRect,
            _color,
            _rotation,
            _origin,
            SpriteEffects.None,
            _layerDepth
        );
    }
}