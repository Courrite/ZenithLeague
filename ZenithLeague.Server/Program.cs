/*
this is ai generated
ill probably rewrite this later, im just so tired
*/

using System;
using System.Threading;

const int defaultPort = 7777;
int port = (args.Length >= 1 && int.TryParse(args[0], out int parsedPort) && parsedPort is >= 1 and <= 65535)
    ? parsedPort
    : defaultPort;

var cts = new CancellationTokenSource();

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

try
{
    await LeagueServer.RunServerAsync(port, cts.Token);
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

