using System;
using Client.Core;
using Client.Frontend;
using Client.Frontend.Screens;
using Monocle;

namespace Celeste.Mod.ZenithLeague;

public class ZenithLeagueModule : EverestModule
{
    #region Module

    public static ZenithLeagueModule Instance { get; private set; }

    public override Type SettingsType => typeof(ZenithLeagueModuleSettings);
    public static ZenithLeagueModuleSettings Settings => (ZenithLeagueModuleSettings)Instance._Settings;

    public override Type SessionType => typeof(ZenithLeagueModuleSession);
    public static ZenithLeagueModuleSession Session => (ZenithLeagueModuleSession)Instance._Session;

    public override Type SaveDataType => typeof(ZenithLeagueModuleSaveData);
    public static ZenithLeagueModuleSaveData SaveData => (ZenithLeagueModuleSaveData)Instance._SaveData;

    public static LocalPlayer LocalPlayer { get; private set; } = new();
    public static FrontendScene FrontendScene { get; private set; }
    public static event Action<FrontendScene> FrontendSceneInitialized;
    private static bool _frontendInitialized = false;
    private static bool _frontendInitPending = false;

    public ZenithLeagueModule()
    {
        Instance = this;
#if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel("ZenithLeague", LogLevel.Verbose);
        Logger.Debug("ZenithLeague", "DEBUG BUILD");

        LocalPlayer.InitializeMock();
#else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel("ZenithLeague", LogLevel.Info);
#endif
    }

    public override void Load()
    {
        FrontendSceneInitialized += OnFrontendSceneInitialized;
        On.Celeste.Overworld.Begin += OnOverworldBegin;
        On.Monocle.Engine.Update += OnEngineUpdate;
    }

    public override void Unload()
    {
        FrontendSceneInitialized -= OnFrontendSceneInitialized;
        On.Celeste.Overworld.Begin -= OnOverworldBegin;
        On.Monocle.Engine.Update -= OnEngineUpdate;
    }

    #endregion

    #region Hooks

    private static void OnOverworldBegin(On.Celeste.Overworld.orig_Begin orig, Overworld self)
    {
        orig(self);

        if (_frontendInitialized)
            return;

        _frontendInitialized = true;
        var scene = new FrontendScene(Instance.Metadata.PathDirectory);
        FrontendScene = scene;
        Engine.Scene = scene;
        _frontendInitPending = true;
    }

    private static void OnEngineUpdate(On.Monocle.Engine.orig_Update orig, Engine self, Microsoft.Xna.Framework.GameTime gameTime)
    {
        orig(self, gameTime);

        if (!_frontendInitPending || FrontendScene is null)
            return;

        if (!ReferenceEquals(self.scene, FrontendScene))
            return;

        _frontendInitPending = false;
        FrontendSceneInitialized?.Invoke(FrontendScene);
    }

    private static void OnFrontendSceneInitialized(FrontendScene scene)
    {
        Logger.Info("ZenithLeague", "Frontend initialized");
        var mockScreen = new MockScreen();
        scene.AddChild(mockScreen);
        mockScreen.Begin();
        Logger.Info("ZenithLeague", Engine.Scene.GetType().FullName);
    }

    #endregion
}