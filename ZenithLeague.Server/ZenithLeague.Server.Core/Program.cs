/*
this is ai generated
ill probably rewrite this later, im just so tired
*/

using System;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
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

PlrTracker.OnAdded += (peer, plr) =>
{
    Console.WriteLine("hoi");
    Server.Send(peer, new Linked(plr.UUID.ToString(), true));
    Server.Broadcast(new Linked(plr.UUID.ToString(), false), [peer]);

    Server.Send(peer, new StartRound(plr.Area));
};

PlrTracker.OnUpdateFast += (peer, plr) =>
{
    Console.WriteLine($"{plr.UUID} {plr.Position}");
    Server.Broadcast(new FastStateUpdate(plr.UUID.ToString(), plr.Position.X, plr.Position.Y), [peer]);
};

PlrTracker.OnUpdateSlow += (peer, plr) =>
{
    Console.WriteLine($"{plr.UUID} {plr.Area}, {plr.Mode}");
    Server.Broadcast(new SlowStateUpdate(plr.UUID.ToString(), plr.Area, plr.Mode), [peer]);
};

ConsoleCancelEventHandler onCancel = (sender, eventArgs) =>
{
    eventArgs.Cancel = true;
    try
    {
        cts.Cancel();
    }
    catch (ObjectDisposedException)
    {
        // Shutdown already finished
    }
};

Console.CancelKeyPress += onCancel;

Console.WriteLine($"Starting ZenithLeague server on port {port} (Ctrl+C to stop)");

void OnPacketReceived(TcpPeer sender, IPacket packet)
{
        switch (packet)
    {
        case FastState fast:
            PlrTracker.UpdateFast(sender, new(fast.X, fast.Y));
            break;

        case SlowState slow:
            PlrTracker.UpdateSlow(sender, slow.AreaId, slow.Mode);
            break;
    }
}

void OnConnected(TcpPeer peer)
{
    PlrTracker.Add(peer);
}

void OnDisconnected(TcpPeer peer)
{
    PlrTracker.Remove(peer);
}

Server.OnPacketReceived += OnPacketReceived;
Server.OnConnected += OnConnected;
Server.OnDisconnected += OnDisconnected;

try
{
    await Server.RunServerAsync();
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    // Clean exit via Ctrl+C
}
finally
{
    Console.CancelKeyPress -= onCancel;
    cts.Dispose();
}

