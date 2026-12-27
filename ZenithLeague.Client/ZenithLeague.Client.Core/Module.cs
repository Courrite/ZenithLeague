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
    private readonly PacketHandler packetHandler = new();
    private readonly WorldSync worldSync = new();
    private CancellationTokenSource connectCts;
    private readonly IPAddress serverHost = IPAddress.Parse("127.0.0.1");
    private readonly int port = 7777;
    private Main s;

    private bool networkStarted = false;
    private int? pendingMapId = null;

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

        packetHandler.Add((StartRound packet) =>
        {
            if (Engine.Scene is GameLoader)
            {
                pendingMapId = packet.MapId;
                return;
            }

            s ??= [];
            s.Start(packet.MapId);
        });

        packetHandler.Add((Linked packet) =>
        {
            var guid = new Guid(packet.Guid);
            plrTracker.Add(guid, packet.you);
            plrTracker.UpdateSlow(guid, packet.AreaId, packet.Mode);
        });

        packetHandler.Add((FastStateUpdate packet) =>
        {
            if (new Guid(packet.Guid) == plrTracker.You)
                return;
            plrTracker.UpdateFast(new Guid(packet.Guid), new(packet.X, packet.Y), packet.Facing, packet.Animation, packet.CurrentAnimationFrame, packet.HairFacing, packet.HairColor);
        });
        
        packetHandler.Add((SlowStateUpdate packet) =>
        {
            if (new Guid(packet.Guid) == plrTracker.You)
                return;
            plrTracker.UpdateSlow(new Guid(packet.Guid), packet.AreaId, packet.Mode);
        });

        worldSync.OnAreaChanged += (area, mode) =>
        {
            client.Send(worldSync.SyncSlow(area, mode));
        };

        plrTracker.OnUpdateFast += (uuid, player) => worldSync.UpdateGhost(player);
        plrTracker.OnUpdateSlow += (uuid, player) => worldSync.UpdateGhost(player);

        client.OnPacketReceived += packetHandler.Call;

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
            (client as IDisposable)?.Dispose();
            client = null;
        }

        s = null;
        networkStarted = false;
        pendingMapId = null;
    }

    private void OnOverworldBegin(On.Celeste.Overworld.orig_Begin orig, Overworld self)
    {
        orig(self);

        s ??= [];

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

        worldSync.Update();

        client.Poll();

        var fastP = worldSync.SyncFast();
        if (fastP is not null)
            client.Send(fastP);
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
