#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Monocle;
using ZenithLeague.Contracts.Network.Packets;

namespace Celeste.Mod.ZenithLeague;

public class WorldSync
{
    private int _lastAreaMode = -1;
    private int _lastAreaId = -1;
    private Level? _level;
    private bool _callAction = false;
    private Dictionary<Guid, Ghost> _ghosts = [];
    public Action<int, int> OnAreaChanged = null!; // area first, mode second
    public void Update()
    {
        if (Engine.Scene is Level level)
        {
            if (_level != level)
                _level = level;

            var area = _level.Session.Area;
            int mode = (int)area.Mode;

            if (area.ID != _lastAreaId || mode != _lastAreaMode)
            {
                _lastAreaId = area.ID;
                _lastAreaMode = mode;
                _callAction = true;
            }
        }
        else
        {
            _lastAreaMode = -1;
            _lastAreaId = -1;
            _level = null;
            _callAction = true;
        }

        if (_callAction)
            OnAreaChanged.Invoke(_lastAreaId, _lastAreaMode);
            _callAction = false;
    }

    public FastState? SyncFast()
    {
        if (_level is not null)
        {
            var player = _level.Tracker.GetEntity<global::Celeste.Player>();
            var sprite = player.Get<PlayerSprite>();

            if (player is not null)
            {
                return new FastState(player.Position.X, player.Position.Y, sprite.FlipX, sprite.CurrentAnimationID, sprite.CurrentAnimationFrame);
            }
        }

        return null;
    }

    public SlowState SyncSlow(int area, int mode)
    {
        return new SlowState(area, mode);
    }

    public void UpdateGhost(Player plr)
    {
        if (_level is null)
            return;

        if (plr.Area != _lastAreaId || plr.Mode != _lastAreaMode)
        {
            var ghostEntity = _ghosts[plr.UUID];
            ghostEntity.RemoveSelf();
            _ghosts.Remove(plr.UUID);
            return;
        }

        if (!_ghosts.TryGetValue(plr.UUID, out var ghost))
        {
            ghost = new((int)plr.Position.X, (int)plr.Position.Y);
            _ghosts[plr.UUID] = ghost;
            _level.Add(ghost);
        }

        var sprite = ghost.Get<PlayerSprite>();
        if (sprite is null)
            return;

        ghost.Position = new((int)plr.Position.X, (int)plr.Position.Y);
        if (sprite.CurrentAnimationID != plr.CurrentAnimationId)
            sprite.Play(plr.CurrentAnimationId);
        int maxFrames = sprite.CurrentAnimationTotalFrames;
        if (maxFrames > 0)
        {
            int safe = ((plr.CurrentAnimationFrame % maxFrames) + maxFrames) % maxFrames;
            if (sprite.CurrentAnimationFrame != safe)
                sprite.SetAnimationFrame(safe);
        }
    }
}

public class Ghost : Entity
{
    public Ghost(int x, int y)
    {
        Position = new(x, y);
        Depth = 1;
        Tag = Tags.Global;
        var sprite = new PlayerSprite(PlayerSpriteMode.MadelineNoBackpack)
        {
            Active = false,
            Color = Color.White * 0.6f,
        };
        sprite.Play("idle");
        Add(sprite);
    }
}