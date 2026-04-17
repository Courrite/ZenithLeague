using System.Collections.Generic;
using Celeste;
using Monocle;

namespace Client.Frontend.Core;

public class UIRoot : Entity
{
    private readonly List<UIElement> _pendingAdds = [];
    private readonly List<UIElement> _pendingRemoves = [];
    private readonly List<UIElement> _children = [];

    public UIRoot()
    {
        Tag = Tags.HUD;
    }

    public void AddChild(UIElement child) => _pendingAdds.Add(child);
    public void RemoveChild(UIElement child) => _pendingRemoves.Add(child);

    public override void Update()
    {
        _children.AddRange(_pendingAdds);
        _pendingAdds.Clear();

        foreach (var child in _pendingRemoves) _children.Remove(child);
        _pendingRemoves.Clear();

        base.Update();
        foreach (var child in _children)
        {
            child.Update();
        }
    }

    public override void Render()
    {
        foreach (var child in _children)
        {
            child.Render();
        }
    }
}