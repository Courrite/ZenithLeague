using System.Collections.Generic;

namespace Client.Frontend.Core;

public abstract class UIElement
{
    private bool _visible = true;
    // private bool _dirty = true;
    private readonly List<UIElement> _pendingAdds = [];
    private readonly List<UIElement> _pendingRemoves = [];
    private readonly List<UIElement> _children = [];

    public bool Visible
    {
        get => _visible;
        set
        {
            if (_visible == value) return;
            _visible = value;
            Invalidate();
        }
    }

    protected void Invalidate()
    {
        // _dirty = true;
    }

    public void AddChild(UIElement child) => _pendingAdds.Add(child);
    public void RemoveChild(UIElement child) => _pendingRemoves.Add(child);

    public virtual void Update()
    {
        _children.AddRange(_pendingAdds);
        _pendingAdds.Clear();

        foreach (var child in _pendingRemoves) _children.Remove(child);
        _pendingRemoves.Clear();

        OnUpdate();
        foreach (var child in _children) child.Update();
    }

    protected virtual void OnUpdate() { }

    public virtual void Render()
    {
        if (!_visible) return;
        OnRender();
        foreach (var child in _children) child.Render();
    }

    protected virtual void OnRender() { }
}