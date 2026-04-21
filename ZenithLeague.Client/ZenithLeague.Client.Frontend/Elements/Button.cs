#nullable enable

using System;
using Monocle;
using Microsoft.Xna.Framework;
using Client.Frontend.Core;
using Microsoft.Xna.Framework.Input;

namespace Client.Frontend.Elements;

public class Button : Frame, IFocusable
{
    private bool _leftPressed = false;
    private bool _rightPressed = false;
    private bool _isMouseOver = false;
    private bool _isFocused = false;

    public bool IsFocused
    {
        get => _isFocused;
    }
    public bool CanFocus { get; set; } = true;

    public UIElement? NextFocusUp { get; set; }
    public UIElement? NextFocusDown { get; set; }
    public UIElement? NextFocusLeft { get; set; }
    public UIElement? NextFocusRight { get; set; }

    public event Action? FocusGained;
    public event Action? FocusLost;
    public event Action<UIInputAction>? InputReceived;

    public event Action? LeftMouseButtonClick;
    public event Action? RightMouseButtonClick;
    public event Action? LeftMouseButtonDown;
    public event Action? RightMouseButtonDown;
    public event Action? LeftMouseButtonUp;
    public event Action? RightMouseButtonUp;
    public event Action? MouseEnter;
    public event Action? MouseLeave;

    public void SetFocus()
    {
        if (!CanFocus || _isFocused) return;

        _isFocused = true;
        FocusGained?.Invoke();
        Invalidate();
    }

    public void LoseFocus()
    {
        if (!_isFocused) return;

        _isFocused = false;
        FocusLost?.Invoke();
        Invalidate();
    }

    protected override void OnUpdate()
    {
        base.OnUpdate();

        var bounds = new Rectangle((int)Position.X, (int)Position.Y, (int)Size.X, (int)Size.Y);
        var mousePos = MInput.Mouse.Position;
        bool isMouseOverNow = bounds.Contains((int)mousePos.X, (int)mousePos.Y);

        if (isMouseOverNow && !_isMouseOver)
        {
            _isMouseOver = true;
            MouseEnter?.Invoke();
        }
        else if (!isMouseOverNow && _isMouseOver)
        {
            _isMouseOver = false;
            MouseLeave?.Invoke();
        }

        if (MInput.Mouse.PressedLeftButton)
        {
            if (bounds.Contains((int)mousePos.X, (int)mousePos.Y))
            {
                LeftMouseButtonDown?.Invoke();
                _leftPressed = true;
            }
            else if (IsFocused)
            {
                LoseFocus();
            }
        }

        if (MInput.Mouse.ReleasedLeftButton && _leftPressed)
        {
            if (bounds.Contains((int)mousePos.X, (int)mousePos.Y))
            {
                LeftMouseButtonClick?.Invoke();
            }

            LeftMouseButtonUp?.Invoke();
            _leftPressed = false;
        }

        if (MInput.Mouse.PressedRightButton)
        {
            if (bounds.Contains((int)mousePos.X, (int)mousePos.Y))
            {
                RightMouseButtonDown?.Invoke();
                _rightPressed = true;
            }
            else if (IsFocused)
            {
                LoseFocus();
            }
        }

        if (MInput.Mouse.ReleasedRightButton && _rightPressed)
        {
            if (bounds.Contains((int)mousePos.X, (int)mousePos.Y))
            {
                RightMouseButtonClick?.Invoke();
            }

            RightMouseButtonUp?.Invoke();
            _rightPressed = false;
        }

        if (_isFocused)
        {
            if (MInput.Keyboard.Pressed(Keys.Up))
            {
                MoveFocusTo(NextFocusUp);
            }
            else if (MInput.Keyboard.Pressed(Keys.Down))
            {
                MoveFocusTo(NextFocusDown);
            }
            else if (MInput.Keyboard.Pressed(Keys.Left))
            {
                MoveFocusTo(NextFocusLeft);
            }
            else if (MInput.Keyboard.Pressed(Keys.Right))
            {
                MoveFocusTo(NextFocusRight);
            }

            if (MInput.Keyboard.Pressed(Keys.Enter) ||
                MInput.Keyboard.Pressed(Keys.Space))
            {
                InputReceived?.Invoke(UIInputAction.Confirm);
            }
        }
    }

    private void MoveFocusTo(UIElement? target)
    {
        if (target is IFocusable focusableTarget)
        {
            LoseFocus();
            focusableTarget.SetFocus();
        }
    }
}