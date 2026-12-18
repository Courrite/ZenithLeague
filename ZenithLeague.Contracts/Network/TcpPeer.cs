using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using ZenithLeague.Contracts.Network.Packets;

namespace ZenithLeague.Contracts.Network;

public class TcpPeer : IDisposable
{
    private TcpClient _socket;
    private StreamReader _reader;
    private StreamWriter _writer;
    private Channel<IPacket> _outgoing;
    private ConcurrentQueue<IPacket> _incoming;
    private CancellationTokenSource _cts;
    private JsonSerializerOptions _jsonOps;
    private bool _closed = false;
    private Task _readTask;
    private Task _writeTask;

    public bool IsConnected => _closed == false && _socket.Connected;

    public TcpPeer(TcpClient sock)
    {
        _socket = sock;
        sock.NoDelay = true;

        var networkStream = _socket.GetStream();
        var utf8nobom = new UTF8Encoding(false);
        _reader = new(networkStream, utf8nobom, false, 1024, true);
        _writer = new(networkStream, utf8nobom, 1024, true);

        var ops = new UnboundedChannelOptions()
        {
            SingleReader = true,
            SingleWriter = false
        };
        _outgoing = Channel.CreateUnbounded<IPacket>(ops);
        _incoming = new();

        _cts = new();
        _jsonOps = new()
        {
            WriteIndented = false
        };
    }

    public void Start()
    {
        _readTask = ReadLoop(_cts.Token);
        _writeTask = WriteLoop(_cts.Token);
    }

    public bool Send(IPacket packet)
    {
        if (_closed)
            return false;
        return _outgoing.Writer.TryWrite(packet);
    }

    public bool TryDequeue(out IPacket packet)
    {
        return _incoming.TryDequeue(out packet);
    }
    
    public async Task ReadLoop(CancellationToken _ct)
    {
        try
        {
            while (!_ct.IsCancellationRequested)
            {
                var line = await _reader.ReadLineAsync(_ct);
                if (line is null)
                    break;
                if (line.Length == 0 | line.IsWhiteSpace())
                    continue;

                var packet = JsonSerializer.Deserialize<IPacket>(line, _jsonOps);
                if (packet is not null)
                    _incoming.Enqueue(packet);
            }
        }
        catch (Exception)
        {
            Dispose();
        }
        finally
        {
            Disconnect();
        }
    }

    public async Task WriteLoop(CancellationToken _ct)
    {
        try {
            await foreach (IPacket packet in _outgoing.Reader.ReadAllAsync(_ct))
            {
                var line = JsonSerializer.Serialize(packet, _jsonOps);
                await _writer.WriteLineAsync(line);
                await _writer.FlushAsync();
            }
        }
        catch (Exception)
        {
            Dispose();
        }
        finally {
            Disconnect();
        }
    }

    public void Disconnect()
    {
        if (_closed == true)
            return;
        _cts.Cancel();
        _writer.Dispose();
        _reader.Dispose();
        _socket.Dispose();
    }

    public void Dispose()
    {
        Disconnect();

        while (true)
        {
            if (_readTask.IsCompleted && _writeTask.IsCompleted)
                break;
        }

        _cts.Dispose();

        GC.SuppressFinalize(this);
    }
}