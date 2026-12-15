using System;
using ZenithLeague.Client.Frontend;

namespace Celeste.Mod.ZenithLeague;

public class ZenithLeagueModule : EverestModule
{
    public static ZenithLeagueModule Instance { get; private set; }

    public override Type SettingsType => typeof(ZenithLeagueModuleSettings);
    public static ZenithLeagueModuleSettings Settings => (ZenithLeagueModuleSettings)Instance._Settings;

    public override Type SessionType => typeof(ZenithLeagueModuleSession);
    public static ZenithLeagueModuleSession Session => (ZenithLeagueModuleSession)Instance._Session;

    public override Type SaveDataType => typeof(ZenithLeagueModuleSaveData);
    public static ZenithLeagueModuleSaveData SaveData => (ZenithLeagueModuleSaveData)Instance._SaveData;

    public ZenithLeagueModule()
    {
        Instance = this;
#if DEBUG
        // debug builds use verbose logging
        Logger.SetLogLevel("ZenithLeague", LogLevel.Verbose);
        Logger.Debug("ZenithLeague", "DEBUG BUILD");
#else
        // release builds use info logging to reduce spam in log files
        Logger.SetLogLevel("ZenithLeague", LogLevel.Info);
#endif
    }

    public override void Load()
    {
        On.Celeste.Overworld.Begin += generator;
    }

    private void generator(On.Celeste.Overworld.orig_Begin orig, Overworld self)
    {
        orig(self);

        var s = new Main();
    }

    public override void Unload()
    {
    }
}