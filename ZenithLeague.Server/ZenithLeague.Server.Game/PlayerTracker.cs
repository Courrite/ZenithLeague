using System;
using System.Collections.Generic;
using System.Numerics;
using System.Security;
using ZenithLeague.Contracts.Network;

namespace ZenithLeague.Server.Game;

public class PlayerTracker
{
    public Dictionary<TcpPeer, Player> Players { get; private set; }

    public Action<TcpPeer, Player> OnAdded;
    public Action<TcpPeer, Player> OnRemoved;
    public Action<TcpPeer, Player> OnUpdateFast;
    public Action<TcpPeer, Player> OnUpdateSlow;

    public PlayerTracker()
    {
        Players = [];
    }

    public void Add(TcpPeer peer)
    {
        Player player = new()
        {
            UUID = new(),
            Position = Vector2.Zero,
            Area = 0,
            Mode = 0
        };

        Add(peer, player);
    }

    public void Add(TcpPeer peer, Player plr)
    {
        Players.Add(peer, plr);

        OnAdded.Invoke(peer, plr);
    }

    public void Remove(TcpPeer peer)
    {
        OnRemoved.Invoke(peer, Players[peer]);
        
        Players.Remove(peer);
    }
    
    public void UpdateFast(TcpPeer peer, Vector2 position, float facing, string animId, int frame, int hairFace, uint hairColor)
    {
        if (!Players.TryGetValue(peer, out var plr) || plr is null)
            return;

        plr.Position = position;
        plr.Facing = facing;
        plr.CurrentAnimationId = animId;
        plr.CurrentAnimationFrame = frame;
        // hair facing omitted cause plr.HairFacing delegates to plr.Facing
        plr.HairColor = hairColor;
        OnUpdateFast?.Invoke(peer, plr);
    }

    public void UpdateSlow(TcpPeer peer, int area = 10, int mode = 0)
    {
        var plr = Players[peer];
        if (plr is null)
            return;

        plr.Area = area;
        plr.Mode = mode;

        OnUpdateSlow.Invoke(peer, plr);
    }
}