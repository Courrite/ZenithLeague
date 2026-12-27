/*
    ai-generated
*/

using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ZenithLeague.Contracts.Network;
using ZenithLeague.Contracts.Network.Packets;
using ZenithLeague.Server.Game;
using ZenithLeague.Server.Network;

const int defaultPort = 7777;
int port = (args.Length >= 1 && int.TryParse(args[0], out int parsedPort) && parsedPort is >= 1 and <= 65535)
    ? parsedPort
    : defaultPort;

var cts = new CancellationTokenSource();
var Server = new Server(port, cts.Token);
var PlrTracker = new PlayerTracker();
var bots = new ConcurrentDictionary<TcpPeer, BotState>();

PlrTracker.OnAdded += (peer, plr) =>
{
    if (plr.UUID == Guid.Empty)
        plr.UUID = Guid.NewGuid();

    Console.WriteLine($"Client connected: {plr.UUID}");
    Server.Send(peer, new Linked(plr.UUID.ToString(), true));
    Server.Broadcast(new Linked(plr.UUID.ToString(), false), [peer]);

    var bot = new BotState();
    bots[peer] = bot;
    Server.Send(peer, new Linked(bot.BotId.ToString(), false));

    Server.Send(peer, new StartRound(10));
};

PlrTracker.OnRemoved += (peer, plr) =>
{
    Console.WriteLine($"Client disconnected: {plr.UUID}");
    bots.TryRemove(peer, out _);
};

PlrTracker.OnUpdateFast += (peer, plr) =>
{
    Server.Broadcast(new FastStateUpdate(plr.UUID.ToString(), plr.Position.X, plr.Position.Y, plr.FacingLeft, plr.CurrentAnimationId, plr.CurrentAnimationFrame), [peer]);

    if (bots.TryGetValue(peer, out var bot))
    {
        bot.TargetX = plr.Position.X;
        bot.TargetY = plr.Position.Y;
        bot.HasPosition = true;
    }
};

PlrTracker.OnUpdateSlow += (peer, plr) =>
{
    Console.WriteLine($"{plr.UUID} Area {plr.Area}, Mode {plr.Mode}");
    Server.Broadcast(new SlowStateUpdate(plr.UUID.ToString(), plr.Area, plr.Mode), [peer]);

    if (bots.TryGetValue(peer, out var bot))
    {
        bot.TargetArea = plr.Area;
        bot.TargetMode = plr.Mode;
        if (plr.Area == -1)
            bot.HasPosition = false;

        Server.Send(peer, new SlowStateUpdate(bot.BotId.ToString(), plr.Area, plr.Mode));
    }
};

void OnPacketReceived(TcpPeer sender, IPacket packet)
{
    switch (packet)
    {
        case FastState fast:
            PlrTracker.UpdateFast(sender, new(fast.X, fast.Y), fast.FacingLeft, fast.Animation, fast.CurrentAnimationFrame);
            break;

        case SlowState slow:
            PlrTracker.UpdateSlow(sender, slow.AreaId, slow.Mode);
            break;
    }
}

Server.OnPacketReceived += OnPacketReceived;
Server.OnConnected += peer => PlrTracker.Add(peer);
Server.OnDisconnected += peer => PlrTracker.Remove(peer);

ConsoleCancelEventHandler onCancel = (sender, eventArgs) =>
{
    eventArgs.Cancel = true;
    try { cts.Cancel(); }
    catch (ObjectDisposedException) { }
};
Console.CancelKeyPress += onCancel;

// Bot orbit simulation loop (~30 FPS / 33ms)
var botTask = Task.Run(async () =>
{
    const float tickSeconds = 0.033f;
    using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(33));

    try
    {
        while (await timer.WaitForNextTickAsync(cts.Token))
        {
            foreach (var (peer, bot) in bots)
            {
                if (!peer.IsConnected || bot.TargetArea == -1 || !bot.HasPosition)
                    continue;

                bot.TickCount++;
                bot.Angle += tickSeconds * 2.5f;

                float bx = bot.TargetX + MathF.Cos(bot.Angle) * 32f;
                float by = bot.TargetY + MathF.Sin(bot.Angle) * 32f;
                
                bool facingLeft = -MathF.Sin(bot.Angle) < 0f;
                int launchFrame = (bot.TickCount / 4) & 7;

                Server.Send(peer, new FastStateUpdate(
                    bot.BotId.ToString(),
                    bx,
                    by,
                    facingLeft,
                    "launch",
                    launchFrame
                ));
                Console.WriteLine(launchFrame);
            }
        }
    }
    catch (OperationCanceledException) { }
});

Console.WriteLine($"Starting ZenithLeague server on port {port} (Ctrl+C to stop)");

try
{
    await Server.RunServerAsync();
}
catch (OperationCanceledException) when (cts.IsCancellationRequested) { }
finally
{
    Console.CancelKeyPress -= onCancel;
    await botTask;
    cts.Dispose();
}

sealed class BotState
{
    public int TickCount { get; set; } = 0;
    public Guid BotId { get; } = Guid.NewGuid();
    public float Angle { get; set; } = 0f;
    public int TargetArea { get; set; } = -1;
    public int TargetMode { get; set; } = -1;
    public float TargetX { get; set; } = 0f;
    public float TargetY { get; set; } = 0f;
    public bool HasPosition { get; set; } = false;
}
