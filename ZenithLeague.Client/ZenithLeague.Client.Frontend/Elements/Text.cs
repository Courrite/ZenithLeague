// using System.Drawing;
// using FontStashSharp.;
// using Client.Frontend.Core;
// using System.IO;
// using System.Numerics;
// using Microsoft.Xna.Framework.Graphics;

// namespace Client.Frontend.Elements;

// public class Text : UIElement
// {
    // private static readonly SpriteBatchRenderer _renderer = new();

    // private FontSystem _fontSystem;
    // private DynamicSpriteFont _renderFont;

//     private string _text = "Placeholder";
//     private Color _color = Color.White;
//     private float _fontSize = 16f;
//     private string _fontPath = "Fonts/Arial.ttf";
//     private Vector4 _size = new(0, 0, 100, 100);
//     private Vector4 _position = Vector4.Zero;
//     private Vector2 _origin = Vector2.Zero;

//     public string FontPath
//     {
//         get => _fontPath;
//         set
//         {
//             if (_fontPath == value) return;
//             _fontPath = value;
//             ReloadFont();
//             Invalidate();
//         }
//     }

//     public float FontSize
//     {
//         get => _fontSize;
//         set
//         {
//             if (_fontSize == value) return;
//             _fontSize = value;
//             _renderFont = _fontSystem.GetFont(_fontSize);
//             Invalidate();
//         }
//     }

//     public Text() : base()
//     {
//         _fontSystem = new FontSystem();
//         ReloadFont();
//     }

//     private void ReloadFont()
//     {
//         _fontSystem.Dispose();
//         _fontSystem = new FontSystem();

//         using var stream = File.OpenRead(_fontPath);
//         _fontSystem.AddFont(stream);

//         _renderFont = _fontSystem.GetFont(_fontSize);
//     }

//     protected override void OnRender()
//     {
//         var pos = new Vector2(_position.X, _position.Y);
//         var sb = Monocle.Draw.SpriteBatch;

//         // Outline by drawing 4 times offset
//         sb.DrawString(_font, _text, pos + new Vector2(-1, 0), Color.Black);
//         sb.DrawString(_font, _text, pos + new Vector2(1, 0), Color.Black);
//         sb.DrawString(_font, _text, pos + new Vector2(0, -1), Color.Black);
//         sb.DrawString(_font, _text, pos + new Vector2(0, 1), Color.Black);

//         // Actual text
//         sb.DrawString(_font, _text, pos, _color);
//     }
// }