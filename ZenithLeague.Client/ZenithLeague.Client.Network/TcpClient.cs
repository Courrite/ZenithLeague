using System;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using ZenithLeague.Contracts.Network;
using ZenithLeague.Contracts.Network.Packets;

namespace ZenithLeague.Client.Network;

public class TcpClient
{
    private TcpPeer _peer;
    private bool _wasConnected;
    
    public EventHandler<IPacket> OnPacketReceived;
    public EventHandler OnDisconnected;

    public bool IsConnected => _peer is not null && _peer.IsConnected;

    public async Task ConnectAsync(IPAddress host, int port, CancellationToken _ct)
    {
        Disconnect();
        var sock = new System.Net.Sockets.TcpClient();
        try
        {
            await sock.ConnectAsync(host, port, _ct);
            _peer = new(sock);
            _peer.Start();
            _wasConnected = true;
        }
        catch
        {
            sock.Dispose();
            throw;
        }
    }
    
    public bool Send(IPacket packet)
    {
        if (_peer is null)
            return false;
        
        return _peer.Send(packet);
    }

    public void Poll()
    {
        if (_peer is null)
            return;
        
        while (_peer.TryDequeue(out IPacket packet))
            OnPacketReceived.Invoke(this, packet);

        if (_wasConnected && !_peer.IsConnected)
        {
            _wasConnected = false;
            OnDisconnected.Invoke(this, null);
        }
    }

    public void Disconnect()
    {
        _wasConnected = false;
        if (_peer is not null)
        {
            _peer.Dispose();
            _peer = null;
        }
    }
}