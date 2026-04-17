// using System.IO;
// using FontStashSharp;
// using Microsoft.Xna.Framework;
// using Microsoft.Xna.Framework.Graphics;
// using Client.Frontend.Core;

// namespace Client.Frontend.Elements;

// public class Text : UIElement
// {
//     private FontSystem _fontSystem;
//     private DynamicSpriteFont _renderFont;

//     private string _text = "Placeholder";
//     private Color _color = Color.White;
//     private float _fontSize = 16f;
//     private string _fontPath = "Fonts/Arial.ttf";
//     private Vector4 _position = Vector4.Zero;
//     private Vector2 _origin = Vector2.Zero;
//     private float _rotation = 0f;
//     private float _scale = 1f;
//     private FontSystemEffect _effect = FontSystemEffect.None;
//     private int _effectAmount = 1;

//     public string Content { get => _text; set { _text = value; Invalidate(); } }
//     public Color Color { get => _color; set { _color = value; Invalidate(); } }
//     public FontSystemEffect Effect { get => _effect; set { _effect = value; Invalidate(); } }
//     public int EffectAmount { get => _effectAmount; set { _effectAmount = value; Invalidate(); } }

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
//         _renderFont.DrawText(
//             Monocle.Draw.SpriteBatch,
//             _text,
//             new Vector2(_position.X, _position.Y),
//             _color,
//             _rotation,
//             _origin,
//             new Vector2(_scale),
//             layerDepth: 0f,
//             effect: _effect,
//             effectAmount: _effectAmount
//         );
//     }
// }