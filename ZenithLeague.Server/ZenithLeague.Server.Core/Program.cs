/*
this is ai generated
ill probably rewrite this later, im just so tired
*/

using System;
using System.Threading;
using System.Threading.Tasks;
using ZenithLeague.Contracts.Network;
using ZenithLeague.Contracts.Network.Packets;
using ZenithLeague.Server.Network;

const int defaultPort = 7777;
int port = (args.Length >= 1 && int.TryParse(args[0], out int parsedPort) && parsedPort is >= 1 and <= 65535)
    ? parsedPort
    : defaultPort;

var cts = new CancellationTokenSource();
var Server = new Server(port, cts.Token);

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
            Server.Broadcast(fast, [sender]);
            Console.WriteLine($"{fast.Pos.X}, {fast.Pos.Y}");
            break;

        case SlowState slow:
            Server.Broadcast(slow, [sender]);
            Console.WriteLine(slow.Room);
            break;
    }
}

void OnConnected(TcpPeer peer)
{
    Task.Delay(3);
    peer.Send(new StartRound(9));
}

Server.OnPacketReceived += OnPacketReceived;
Server.OnConnected += OnConnected;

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

