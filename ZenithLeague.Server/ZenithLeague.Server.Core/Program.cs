/*
    ai-generated
*/

using System;
using System.Threading;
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

PlrTracker.OnAdded += (peer, plr) =>
{
    if (plr.UUID == Guid.Empty)
        plr.UUID = Guid.NewGuid();

    Console.WriteLine($"Client connected: {plr.UUID}");
    Server.Send(peer, new Linked(plr.UUID.ToString(), true, plr.Area, plr.Mode));
    Server.Broadcast(new Linked(plr.UUID.ToString(), false, plr.Area, plr.Mode), [peer]);

    foreach (var otherPlayer in PlrTracker.Players)
    {
        if (otherPlayer.Value == plr)
            continue;

        Server.Send(peer, new Linked(otherPlayer.Value.UUID.ToString(), false, otherPlayer.Value.Area, otherPlayer.Value.Mode));
    }

    Server.Send(peer, new StartRound(10));
};

PlrTracker.OnRemoved += (peer, plr) =>
{
    Console.WriteLine($"Client disconnected: {plr.UUID}");
};

PlrTracker.OnUpdateFast += (peer, plr) =>
{
    Server.Broadcast(new FastStateUpdate(plr.UUID.ToString(), plr.Position.X, plr.Position.Y, plr.Facing, plr.CurrentAnimationId, plr.CurrentAnimationFrame, plr.HairFacing, plr.HairColor), [peer]);
};

PlrTracker.OnUpdateSlow += (peer, plr) =>
{
    Console.WriteLine($"{plr.UUID} Area {plr.Area}, Mode {plr.Mode}");
    Server.Broadcast(new SlowStateUpdate(plr.UUID.ToString(), plr.Area, plr.Mode), [peer]);
};

void OnPacketReceived(TcpPeer sender, IPacket packet)
{
    switch (packet)
    {
        case FastState fast:
            PlrTracker.UpdateFast(sender, new(fast.X, fast.Y), fast.Facing, fast.Animation, fast.CurrentAnimationFrame, fast.HairFacing, fast.HairColor);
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

Console.WriteLine($"Starting ZenithLeague server on port {port} (Ctrl+C to stop)");

try
{
    await Server.RunServerAsync();
}
catch (OperationCanceledException) when (cts.IsCancellationRequested) { }
finally
{
    Console.CancelKeyPress -= onCancel;
    cts.Dispose();
}