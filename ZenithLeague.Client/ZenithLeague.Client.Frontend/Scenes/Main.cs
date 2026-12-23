#nullable enable

using System.Collections;
using System.Collections.Generic;
using Celeste;
using Celeste.Mod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Monocle;

namespace ZenithLeague.Client.Frontend;

public class Main : Scene
{
    private readonly List<Button> _nav = [];
    private Button? picked = null;
    private int navNum = 0;
    private readonly Image frame;
    private readonly Text txt;
    private bool isStarting = false;

    public Main()
    {
        Add(new EverythingRenderer());

        txt = new Text()
        {
            Content = navNum.ToString(),
            PixelFont = Fonts.Load("PMingLiU") ?? Dialog.Languages["english"].Font,
            Size = new(0.4f, 0.4f)
        };

        frame = new()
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
        if (isStarting)
            return;

        if (area < 0 || area >= AreaData.Areas.Count)
        {
            Logger.Log(LogLevel.Error, "ZenithLeague", $"Invalid Area ID: {area}");
            return;
        }

        isStarting = true;
        frame.Color = Color.Red;

        if (Engine.Scene != this)
            Engine.Scene = this;

        var starter = new Entity();
        starter.Add(new Coroutine(StartRoutine(area)));
        Add(starter);
    }

    private IEnumerator StartRoutine(int area)
    {
        yield return 0.5f;

        if (SaveData.Instance is null)
            SaveData.InitializeDebugMode();

        AreaKey key = new(area, AreaMode.Normal);
        Session ses = new(key);
        LevelEnter.Go(ses, fromSaveData: false);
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
