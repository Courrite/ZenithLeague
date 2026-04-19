using System.Drawing;
using Celeste;
using Client.Frontend.Core;
using Client.Frontend.Elements;
using Client.Frontend.Typography;
using Microsoft.Xna.Framework;

namespace Client.Frontend.Screens;

public class MockScreen : UIElement
{
    readonly Frame _redFrame = new() { Color = Microsoft.Xna.Framework.Color.Red, Size = new(0, 0, 100, 100), Position = new(0, 0, 100, 100) };
    readonly Frame _greenFrame = new() { Color = Microsoft.Xna.Framework.Color.Green, Size = new(0, 0, 100, 100), Position = new(0, 0, 200, 100) };
    readonly Frame _blueFrame = new() { Color = Microsoft.Xna.Framework.Color.Blue, Size = new(0, 0, 100, 100), Position = new(0, 0, 300, 100) };
    readonly Image _imageFrame = new() { Size = new(0, 0, 100, 100), Position = new(0, 0, 400, 100) };
    readonly Text _text = new()
    {
        Position = new(0, 0, 100, 500),
        FontSize = 48f,
        Content = "Hello, world!",
        FontPath = "Fonts/PMingLiU.ttf",
        Aliased = false,
        Effects = []
    };

    public MockScreen() : base()
    {
        _imageFrame.Texture = GFX.Gui["zenithleague/test/poop"].Texture.Texture;

        AddChild(_redFrame);
        AddChild(_greenFrame);
        AddChild(_blueFrame);
        AddChild(_imageFrame);
        AddChild(_text);
    }

    public void Begin()
    {
        Visible = true;
    }

    public void End()
    {
        Visible = false;
    }

    protected override void OnRender()
    {

    }
}