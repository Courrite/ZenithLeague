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

            if (player is not null)
            {
                var sprite = player.Get<PlayerSprite>();
                var hair = player.Get<PlayerHair>();
                float facing = sprite.Scale.X * (int)player.Facing;
                return new FastState(
                    player.Position.X, // pos
                    player.Position.Y, // pos
                    facing, // player facing
                    sprite.CurrentAnimationID, // animation string id
                    sprite.CurrentAnimationFrame, // animation frame
                    (int)player.Facing, // hair facing
                    hair.Color.PackedValue // hair color
                );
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
            if (_ghosts.TryGetValue(plr.UUID, out var existingGhost))
                existingGhost.RemoveSelf();
            _ghosts.Remove(plr.UUID);
            return;
        }

        if (!_ghosts.TryGetValue(plr.UUID, out var ghost))
        {
            ghost = new(plr);
            _ghosts[plr.UUID] = ghost;
            _level.Add(ghost);
        }

        var sprite = ghost.Sprite;
        var hair = ghost.Hair;

        ghost.Position = new((int)plr.Position.X, (int)plr.Position.Y);
        if (plr.CurrentAnimationId is not null && sprite.CurrentAnimationID != plr.CurrentAnimationId && sprite.Has(plr.CurrentAnimationId))
            sprite.Play(plr.CurrentAnimationId);
        int maxFrames = sprite.CurrentAnimationTotalFrames;
        if (maxFrames > 0)
        {
            int safe = ((plr.CurrentAnimationFrame % maxFrames) + maxFrames) % maxFrames;
            if (sprite.CurrentAnimationFrame != safe)
                sprite.SetAnimationFrame(safe);
        }
        sprite.Scale.X = plr.Facing;
        hair.Facing = (Facings)plr.HairFacing;
        hair.Color = new Color(
            (byte)plr.HairColor,
            (byte)(plr.HairColor >> 8),
            (byte)(plr.HairColor >> 16),
            (byte)(plr.HairColor >> 24)
        );
    }
}

public class Ghost : Entity
{
    public PlayerSprite Sprite;
    public PlayerHair Hair;
    public Ghost(Player plr)
    {
        Position = new(plr.Position.X, plr.Position.Y);
        Depth = 1;
        Tag = Tags.Global;
        Sprite = new PlayerSprite(PlayerSpriteMode.MadelineNoBackpack)
        {
            Active = false,
            Color = Color.White,
        };
        Hair = new PlayerHair(Sprite);
        Sprite.Play("idle");
        Add(Hair);
        Hair.Start();
        Add(Sprite);
    }

    public override void Update()
    {
        base.Update();

        Hair.AfterUpdate();
    }
}