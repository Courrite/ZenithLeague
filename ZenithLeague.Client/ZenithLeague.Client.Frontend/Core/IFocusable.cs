#nullable enable

using System;

namespace Client.Frontend.Core;

public interface IFocusable
{
    bool IsFocused { get; }
    bool CanFocus { get; set; }

    UIElement? NextFocusUp { get; set; }
    UIElement? NextFocusDown { get; set; }
    UIElement? NextFocusLeft { get; set; }
    UIElement? NextFocusRight { get; set; }

    event Action? FocusGained;
    event Action? FocusLost;
    event Action<UIInputAction> InputReceived;

    void SetFocus();
    void LoseFocus();
}