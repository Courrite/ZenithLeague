namespace ZenithLeague.Client.Frontend;

using Microsoft.Xna.Framework;
using System;
using Monocle;
using Celeste;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

public class Main : Scene
{
    private readonly List<Button> _nav = [];
    private Button? picked = null;
    private int navNum = 0;
    private Text txt;

    public Main()
    {
        var renderer = new EverythingRenderer();
        RendererList.Add(renderer);
        Engine.Scene = this;

        txt = new Text(this)
        {
            Content = navNum.ToString(),
            PixelFont = Fonts.Load("PMingLiU"),
            Size = new(0.4f, 0.4f)
        };

        Button btn = new(this)
        {
            Size = new(100, 100),
            Color = Color.White,
            Position = new(0, 50)
        };
        
        btn.OnClick += (sender, e) =>
        {
            List<(int, AreaMode)> c = [];

            foreach (AreaData data in AreaData.Areas)
            {
                if (data.Interlude)
                    continue;
                
                if (data.Mode.Length == 0 || data.Mode[0] is null)
                    continue;

                c.Add((data.ID, AreaMode.Normal));
            }

            if (c.Count == 0)
                return;

            if (SaveData.Instance is null)
                SaveData.InitializeDebugMode();

            (int, AreaMode) chosen = Calc.Random.Choose(c);
            AreaKey key = new(chosen.Item1, chosen.Item2);
            Session ses = new(key);

            Engine.Scene = new LevelLoader(ses);
        };

        Add(txt);
        Add(btn);

        _nav.Add(btn);
        picked = _nav[0];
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
            txt.Content = navNum.ToString();
        }
        else if (MInput.Keyboard.Pressed(Keys.Left))
        {
            navNum = (navNum - 1 + _nav.Count) % _nav.Count;
            picked = _nav[navNum];
            txt.Content = navNum.ToString();
        }
        else if (MInput.Keyboard.Pressed(Keys.Enter))
        {
            picked?.Click();
        }
    }
}
