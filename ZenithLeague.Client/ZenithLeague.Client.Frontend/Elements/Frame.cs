using System;
using Celeste.Mod;
using Client.Frontend.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;

namespace Client.Frontend.Elements;

public abstract class Frame : UIElement
{
    private Texture2D _pixel;
    private Color _color = Color.White;
    private Vector4 _size = new(0, 0, 100, 100);
    private Vector4 _position = Vector4.Zero;
    private Vector2 _origin = Vector2.Zero;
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

    public Frame()
    {
        _pixel = CreateWhitePixel(Engine.Graphics.GraphicsDevice);
    }

    protected override void OnRender()
    {   
        if (_pixel == null || _pixel.IsDisposed)
        {
            _pixel = CreateWhitePixel(Engine.Graphics.GraphicsDevice);
        }

        var finalPos = new Vector2(_position.X * Engine.Graphics.GraphicsDevice.Viewport.Width + _position.Z,
        _position.Y * Engine.Graphics.GraphicsDevice.Viewport.Height + _position.W);
        var finalSize = new Vector2(_size.X * Engine.Graphics.GraphicsDevice.Viewport.Width + _size.Z,
        _size.Y * Engine.Graphics.GraphicsDevice.Viewport.Height + _size.W);
        Draw.SpriteBatch.Draw(_pixel, finalPos, null, _color, _rotation, _origin, finalSize, SpriteEffects.None, _layerDepth);
    }

    private static Texture2D CreateWhitePixel(GraphicsDevice graphicsDevice)
    {
        var pixel = new Texture2D(graphicsDevice, 1, 1);
        pixel.SetData([Color.White]);
        return pixel;
    }
}