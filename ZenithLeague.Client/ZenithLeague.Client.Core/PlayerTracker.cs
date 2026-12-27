using System;
using System.Collections.Generic;
using System.Numerics;
using ZenithLeague.Client.Network;
using ZenithLeague.Contracts.Network.Packets;

namespace Celeste.Mod.ZenithLeague;

public class PlayerTracker
{
    public Dictionary<Guid, Player> Players { get; private set; }
    public Guid You;

    public event Action<Guid, Player> OnAdded;
    public event Action<Guid, Player> OnRemoved;
    public event Action<Guid, Player> OnUpdateFast;
    public event Action<Guid, Player> OnUpdateSlow;

    public PlayerTracker()
    {
        Players = [];
    }

    public void Add(Guid guid, bool you)
    {
        Player player = new()
        {
            UUID = guid,
            Position = Vector2.Zero,
            Area = 0,
            Mode = 0
        };

        You = you ? guid : You;

        Add(guid, player);
    }

    public void Add(Guid guid, Player plr)
    {
        Players[guid] = plr;
        OnAdded?.Invoke(guid, plr);
    }

    public void Remove(Guid guid)
    {
        if (Players.Remove(guid, out var plr))
        {
            OnRemoved?.Invoke(guid, plr);
        }
    }

    public void UpdateFast(Guid guid, Vector2 position, float facing, string animId, int frame, int hairFacing, uint hairColor)
    {
        if (!Players.TryGetValue(guid, out var plr) || plr is null)
            return;

        plr.Position = position;
        plr.Facing = facing;
        plr.CurrentAnimationId = animId;
        plr.CurrentAnimationFrame = frame;
        // hair facing omitted cause plr.HairFacing delegates to plr.Facing
        plr.HairColor = hairColor;
        OnUpdateFast?.Invoke(guid, plr);
    }

    public void UpdateSlow(Guid guid, int area = 10, int mode = 0)
    {
        if (!Players.TryGetValue(guid, out var plr) || plr is null)
            return;

        plr.Area = area;
        plr.Mode = mode;
        OnUpdateSlow?.Invoke(guid, plr);
    }
}
