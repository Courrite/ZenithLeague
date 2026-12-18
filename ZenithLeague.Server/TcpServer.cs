/*
this is ai generated
ill probably rewrite this later, im just so tired
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using ZenithLeague.Contracts.Network;
using ZenithLeague.Contracts.Network.Packets;

public static class LeagueServer
{
    private static readonly TimeSpan RoundInterval = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(15);

    private static readonly int[] MapPool =
    {
        1,
        2,
        3,
        4,
        5,
        6,
        7,
        8,
        10
    };

    public static async Task RunServerAsync(int port, CancellationToken cancelToken = default)
    {
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();

        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancelToken);
        var incomingPeers = Channel.CreateUnbounded<TcpPeer>(new UnboundedChannelOptions
        {
            SingleWriter = true,
            SingleReader = true
        });

        var peers = new List<TcpPeer>();
        long lastStartStamp = Stopwatch.GetTimestamp();
        int? lastMapSid = null;

        Task acceptTask = AcceptLoopAsync(listener, incomingPeers, linkedCts.Token);
        PeriodicTimer? timer = null;

        try
        {
            timer = new PeriodicTimer(TickInterval);
            while (await timer.WaitForNextTickAsync(linkedCts.Token))
            {
                // 1. Drain newly accepted sockets into the single-owner list
                while (incomingPeers.Reader.TryRead(out TcpPeer? newPeer))
                {
                    peers.Add(newPeer);
                }

                // 2. Remove only disconnected peers (iterate backward for safe removal)
                for (int i = peers.Count - 1; i >= 0; i--)
                {
                    if (!peers[i].IsConnected)
                    {
                        peers[i].Dispose();
                        peers.RemoveAt(i);
                    }
                }

                // 3. Relay each sender's packets to all other connected peers
                foreach (TcpPeer sender in peers)
                {
                    while (sender.TryDequeue(out IPacket? packet))
                    {
                        if (packet is null)
                        {
                            continue;
                        }

                        foreach (TcpPeer target in peers)
                        {
                            if (!ReferenceEquals(target, sender))
                            {
                                target.Send(packet);
                            }
                        }
                    }
                }

                // 4. Force-start all currently connected clients every 30 seconds
                if (Stopwatch.GetElapsedTime(lastStartStamp) >= RoundInterval)
                {
                    lastStartStamp = Stopwatch.GetTimestamp();
                    if (peers.Count > 0) // Change to >= 2 to wait for at least two clients
                    {
                        int mapSid = PickRandomMap(lastMapSid);
                        lastMapSid = mapSid;
                        var packet = new StartRound(mapSid);

                        foreach (TcpPeer peer in peers)
                        {
                            peer.Send(packet);
                        }
                    }
                }
            }
        }
        catch (OperationCanceledException) when (cancelToken.IsCancellationRequested)
        {
            // Normal shutdown
        }
        finally
        {
            linkedCts.Cancel();
            listener.Stop(); // Stop does not close already-accepted sockets
            incomingPeers.Writer.TryComplete();
            timer?.Dispose();

            try
            {
                await acceptTask;
            }
            catch (OperationCanceledException)
            {
                // Expected when linkedCts cancels AcceptTcpClientAsync
            }

            foreach (TcpPeer peer in peers)
            {
                peer.Dispose();
            }

            while (incomingPeers.Reader.TryRead(out TcpPeer? leftoverPeer))
            {
                leftoverPeer.Dispose();
            }

            linkedCts.Dispose();
        }
    }

    private static int PickRandomMap(int? previousMapSid)
    {
        if (MapPool.Length == 0)
        {
            throw new InvalidOperationException("MapPool cannot be empty.");
        }

        if (MapPool.Length == 1)
        {
            return MapPool[0];
        }

        int candidate = MapPool[Random.Shared.Next(MapPool.Length)];
        while (candidate == previousMapSid)
        {
            candidate = MapPool[Random.Shared.Next(MapPool.Length)];
        }

        return candidate;
    }

    private static async Task AcceptLoopAsync(
        TcpListener listener,
        Channel<TcpPeer> incomingPeers,
        CancellationToken cancelToken)
    {
        try
        {
            while (!cancelToken.IsCancellationRequested)
            {
                TcpClient socket = await listener.AcceptTcpClientAsync(cancelToken);
                var peer = new TcpPeer(socket);
                peer.Start();

                if (!incomingPeers.Writer.TryWrite(peer))
                {
                    peer.Dispose();
                }
            }
        }
        catch (OperationCanceledException) when (cancelToken.IsCancellationRequested)
        {
            // Normal shutdown
        }
    }
}
