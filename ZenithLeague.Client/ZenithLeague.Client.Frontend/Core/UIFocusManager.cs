#nullable enable

using Microsoft.Xna.Framework.Input;
using Monocle;

namespace Client.Frontend.Core;

public class UIFocusManager
{
    private IFocusable? _focused;

    public void SetFocus(IFocusable? target)
    {
        if (_focused == target) return;
        _focused?.OnFocusLost();
        _focused = target;
        _focused?.OnFocusGained();
    }

    public void Update()
    {
        if (_focused == null) return;

        var kb = MInput.Keyboard;
        var gp = MInput.GamePads[0];
        const float deadzone = 0.2f;

        if (kb.Pressed(Keys.Up) || gp.DPadUpPressed || gp.LeftStickUpPressed(deadzone))
            _focused.OnInput(UIInputAction.Up);
        else if (kb.Pressed(Keys.Down) || gp.DPadDownPressed || gp.LeftStickDownPressed(deadzone))
            _focused.OnInput(UIInputAction.Down);
        else if (kb.Pressed(Keys.Left) || gp.DPadLeftPressed || gp.LeftStickLeftPressed(deadzone))
            _focused.OnInput(UIInputAction.Left);
        else if (kb.Pressed(Keys.Right) || gp.DPadRightPressed || gp.LeftStickRightPressed(deadzone))
            _focused.OnInput(UIInputAction.Right);
        else if (kb.Pressed(Keys.Enter, Keys.Z) || gp.Pressed(Buttons.A))
            _focused.OnInput(UIInputAction.Confirm);
        else if (kb.Pressed(Keys.Escape, Keys.X) || gp.Pressed(Buttons.B))
            _focused.OnInput(UIInputAction.Cancel);
    }
}