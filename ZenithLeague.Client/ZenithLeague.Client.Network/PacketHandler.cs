using System;
using System.Collections.Generic;
using Celeste.Mod;
using ZenithLeague.Contracts.Network.Packets;

namespace ZenithLeague.Client.Network;

public class PacketHandler
{
    private readonly Dictionary<Type, Action<IPacket>> _packetHandlers = [];

    public void Add<T>(Action<T> handler) where T : IPacket
    {
        _packetHandlers.Add(typeof(T), packet => handler((T)packet));
    }

    public void Remove<T>() where T : IPacket
    {
        _packetHandlers.Remove(typeof(T));
    }

    public void Call(IPacket packet)
    {
        if (!_packetHandlers.TryGetValue(packet.GetType(), out var f) || f is null)
        {
            Logger.Log("ZenithLeague", $"Unhandled packet: {packet.GetType()}");
            return;
        }

        f.Invoke(packet);
    }
}