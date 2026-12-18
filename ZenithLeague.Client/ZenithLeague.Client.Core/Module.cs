using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using AsmResolver.DotNet.Code.Cil;
using Microsoft.Xna.Framework;
using ZenithLeague.Client.Frontend;
using ZenithLeague.Client.Network;
using ZenithLeague.Contracts.Network.Packets;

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

    private TcpClient client;
    private CancellationTokenSource connectCts;
    private IPAddress serverHost = IPAddress.Parse("127.0.0.1");
    private int port = 7777;
    private Main s;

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

        client = new();
        client.OnPacketReceived += (sender, e) =>
        {
            var pac = (StartRound)e;
            s.Start(pac.MapId);
        };
        On.Celeste.Celeste.Update += OnUpdate;
        connectCts = new CancellationTokenSource();
        _ = Connect(serverHost, port, connectCts.Token);
    }

    private void OnUpdate(On.Celeste.Celeste.orig_Update orig, Celeste self, GameTime gt)
    {
        orig(self, gt);

        client.Poll();
    }

    private void generator(On.Celeste.Overworld.orig_Begin orig, Overworld self)
    {
        orig(self);

        s = [];
    }


    public override void Unload()
    {
        
    }

    private async Task Connect(IPAddress host, int port, CancellationToken ct)
    {
        if (client is null)
        {
            return;
        }

        try
        {
            await client.ConnectAsync(host, port, ct);
            Logger.Log(LogLevel.Info, "ZenithLeague", $"Connected to {host}:{port}");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            
        }
        catch (Exception ex)
        {
            Logger.Log(LogLevel.Error, "ZenithLeague", $"Failed to connect to {host}:{port}: {ex}");
        }
    }
}