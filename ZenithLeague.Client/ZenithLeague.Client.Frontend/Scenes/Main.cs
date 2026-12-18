#nullable enable

namespace ZenithLeague.Client.Frontend;

using Microsoft.Xna.Framework;
using Monocle;
using Celeste;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Threading.Tasks;

public class Main : Scene
{
    private readonly List<Button> _nav = [];
    private Button? picked = null;
    private int navNum = 0;
    private Image frame;

    public Main()
    {
        var renderer = new EverythingRenderer();
        RendererList.Add(renderer);
        Engine.Scene = this;

        var txt = new Text(this)
        {
            Content = navNum.ToString(),
            PixelFont = Fonts.Load("PMingLiU"),
            Size = new(0.4f, 0.4f)
        };

        frame = new(this)
        {
            Size = new(100, 100),
            Color = Color.White,
            Position = new(0, 50)
        };

        Add(txt);
        Add(frame);
    }

    public void Start(int area)
    {
        frame.Color = Color.Red;
        
        Task.Delay(3);
        
        if (SaveData.Instance is null)
                SaveData.InitializeDebugMode();

        AreaKey key = new(area, AreaMode.Normal);
        Session ses = new(key);
        Engine.Scene = new LevelLoader(ses);
    }

    public override void Update()
    {
        base.Update();

        if (_nav.Count == 0)
            return;

        if (MInput.Keyboard.Pressed(Keys.Right))
        {
            navNum = (navNum + 1) % _nav.Count;
            picked = _nav[navNum];
            // txt.Content = navNum.ToString();
        }
        else if (MInput.Keyboard.Pressed(Keys.Left))
        {
            navNum = (navNum - 1 + _nav.Count) % _nav.Count;
            picked = _nav[navNum];
            // txt.Content = navNum.ToString();
        }
        else if (MInput.Keyboard.Pressed(Keys.Enter))
        {
            picked?.Click();
        }
    }
}
