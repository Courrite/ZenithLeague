using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Client.Frontend.Typography;

public class FontAtlas(GraphicsDevice graphics, int width, int height) : IDisposable
{
    private readonly GraphicsDevice _graphics = graphics;
    private readonly Color[] _data = new Color[width * height];

    private int _currentX = 0;
    private int _currentY = 0;
    private int _rowHeight = 0;

    public Texture2D Texture { get; private set; } = new Texture2D(graphics, width, height);
    public int Width { get; } = width;
    public int Height { get; } = height;

    public bool TryPack(byte[] bitmap, int width, int height, out int atlasX, out int atlasY)
    {
        atlasX = 0;
        atlasY = 0;

        if (_currentX + width > Width)
        {
            _currentX = 0;
            _currentY += _rowHeight;
            _rowHeight = 0;
        }

        if (_currentY + height > Height)
            return false;

        atlasX = _currentX;
        atlasY = _currentY;

        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                byte alpha = bitmap[y * width + x];
                _data[(_currentY + y) * Width + _currentX + x] = new Color(alpha, alpha, alpha, alpha);
            }

        Texture.SetData(_data);

        _currentX += width;
        _rowHeight = Math.Max(_rowHeight, height);

        return true;
    }

    public void Dispose()
    {
        Texture.Dispose();
        GC.SuppressFinalize(this);
    }
}