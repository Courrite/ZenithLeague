using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Monocle;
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
    private readonly PlayerTracker plrTracker = new();
    private CancellationTokenSource connectCts;
    private readonly IPAddress serverHost = IPAddress.Parse("127.0.0.1");
    private readonly int port = 7777;
    private Guid you;
    private Main s;

    private bool networkStarted = false;
    private int? pendingMapId = null;
    private int lastAreaId = -1;
    private int lastAreaMode = -1;

    public ZenithLeagueModule()
    {
        Instance = this;
#if DEBUG
        Logger.SetLogLevel("ZenithLeague", LogLevel.Verbose);
        Logger.Debug("ZenithLeague", "DEBUG BUILD");
#else
        Logger.SetLogLevel("ZenithLeague", LogLevel.Info);
#endif
    }

    public override void Load()
    {
        client = new TcpClient();
        client.OnPacketReceived += ProcessPacket;

        On.Celeste.Overworld.Begin += OnOverworldBegin;
        On.Celeste.Celeste.Update += OnUpdate;
    }

    public override void Unload()
    {
        On.Celeste.Overworld.Begin -= OnOverworldBegin;
        On.Celeste.Celeste.Update -= OnUpdate;

        connectCts?.Cancel();
        connectCts?.Dispose();
        connectCts = null;

        if (client is not null)
        {
            client.OnPacketReceived -= ProcessPacket;
            (client as IDisposable)?.Dispose();
            client = null;
        }

        s = null;
        networkStarted = false;
        pendingMapId = null;
        lastAreaId = -1;
        lastAreaMode = -1;
    }

    public void ProcessPacket(IPacket packet)
    {
        switch (packet)
        {
            case StartRound start:
            {
                if (Engine.Scene is GameLoader)
                {
                    pendingMapId = start.MapId;
                    break;
                }

                s ??= [];
                s.Start(start.MapId);
                break;
            }
            case Linked upd:
            {
                var guid = new Guid(upd.Guid);
                plrTracker.Add(guid);
                if (upd.you)
                    you = guid;
                break;
            }
            case FastStateUpdate upd:
            {
                if (new Guid(upd.Guid) == you)
                    break;
                plrTracker.UpdateFast(new Guid(upd.Guid), new(upd.X, upd.Y));
                break;
            }
            case SlowStateUpdate upd:
            {
                if (new Guid(upd.Guid) == you)
                    break;
                plrTracker.UpdateSlow(new Guid(upd.Guid), upd.AreaId, upd.Mode);
                break;
            }
        }
    }

    private void OnOverworldBegin(On.Celeste.Overworld.orig_Begin orig, Overworld self)
    {
        orig(self);

        s ??= new Main();

        if (!networkStarted)
        {
            networkStarted = true;
            connectCts = new CancellationTokenSource();
            _ = Connect(serverHost, port, connectCts.Token);
        }

        if (pendingMapId is int mapId)
        {
            pendingMapId = null;
            s.Start(mapId);
        }
    }

    private void OnUpdate(On.Celeste.Celeste.orig_Update orig, Celeste self, GameTime gt)
    {
        orig(self, gt);

        client?.Poll();

        if (Engine.Scene is Level level)
        {
            var area = level.Session.Area;
            var player = level.Tracker.GetEntity<global::Celeste.Player>();

            if (player is not null)
            {
                Logger.Log("ZenithLeague", $"{player.Position}");
                client?.Send(new FastState(player.Position.X, player.Position.Y));
            }

            int mode = (int)area.Mode;
            if (area.ID != lastAreaId || mode != lastAreaMode)
            {
                lastAreaId = area.ID;
                lastAreaMode = mode;
                client?.Send(new SlowState(area.ID, mode));
            }
        }
        else if (lastAreaId != -1)
        {
            lastAreaId = -1;
            lastAreaMode = -1;
        }
    }

    private async Task Connect(IPAddress host, int port, CancellationToken ct)
    {
        if (client is null)
            return;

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
