#nullable enable

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using ZenithLeague.Contracts.Network;
using ZenithLeague.Contracts.Network.Packets;

namespace ZenithLeague.Server.Network;

public class Server
{
    private TcpListener _listener;
    private CancellationTokenSource _cts;
    private Channel<TcpPeer> _incoming;
    private List<TcpPeer> _peers;
    private Task acceptTask = Task.CompletedTask;

    public Action<TcpPeer> OnConnected = null!;
    public Action<TcpPeer, IPacket> OnPacketReceived = null!;
    public Action<TcpPeer> OnDisconnected = null!;

    public Server(int port, CancellationToken ct = default)
    {
        _listener = new(IPAddress.Any, port);
        _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);

        var ops = new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = true
        };
        _incoming = Channel.CreateUnbounded<TcpPeer>(ops);

        _peers = [];
    }

    public void Broadcast(IPacket packet, List<TcpPeer>? except)
    {
        foreach (TcpPeer peer in _peers)
        {
            if (except is not null && except.Contains(peer))
                continue;
            
            Send(peer, packet);
        }
    }

    public bool Send(TcpPeer peer, IPacket packet)
    {
        return peer.Send(packet);
    }

    public async Task RunServerAsync()
    {
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(15));

        _listener.Start();
        acceptTask = AcceptLoopAsync();

        try
        {
            while (await timer.WaitForNextTickAsync(_cts.Token))
            {
                while (_incoming.Reader.TryRead(out TcpPeer? peer))
                {
                    _peers.Add(peer);
                    OnConnected.Invoke(peer);
                }

                for (int i = _peers.Count - 1; i >= 0; i--)
                {
                    if (!_peers[i].IsConnected)
                    {
                        OnDisconnected.Invoke(_peers[i]);
                        _peers[i].Disconnect();
                        _peers.RemoveAt(i);
                    }
                }

                foreach (TcpPeer peer in _peers) {
                    while (peer.TryDequeue(out IPacket packet)) {
                        if (packet is not null)
                            OnPacketReceived.Invoke(peer, packet);
                    }
                }
            }
        }
        catch (OperationCanceledException) when (_cts.IsCancellationRequested) {}
        finally
        {
            _cts.Cancel();
            _listener.Stop();
            _incoming.Writer.TryComplete();

            try
            {
                await acceptTask;
            }
            catch (OperationCanceledException) {}

            foreach (TcpPeer peer in _peers)
                peer.Dispose();

            while (_incoming.Reader.TryRead(out TcpPeer? leftoverPeer))
                leftoverPeer.Dispose();

            _cts.Dispose();
        }
    }

    private async Task AcceptLoopAsync()
    {
        try
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                TcpClient socket = await _listener.AcceptTcpClientAsync(_cts.Token);
                var peer = new TcpPeer(socket);
                peer.Start();

                if (!_incoming.Writer.TryWrite(peer))
                    peer.Dispose();
            }
        }
        catch (OperationCanceledException) when (_cts.Token.IsCancellationRequested) {}
    }
}
