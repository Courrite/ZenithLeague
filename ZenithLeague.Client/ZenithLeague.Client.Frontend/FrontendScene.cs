using Celeste;
using Client.Frontend.Core;
using Monocle;

namespace Client.Frontend;

public class FrontendScene : Scene
{
    public static FrontendScene Instance { get; private set; }

    private readonly UIRoot _uiRoot;
    private FrontendRenderer _renderer;

    public string ModDirectory { get; private set; } = null;

    public FrontendScene(string modDirectory)
    {
        Instance = this;
        ModDirectory = modDirectory;
        _uiRoot = [];
        _renderer = new(_uiRoot);
    }

    public void AddChild(UIElement child) => _uiRoot.AddChild(child);
    public void RemoveChild(UIElement child) => _uiRoot.RemoveChild(child);

    public override void Begin()
    {
        base.Begin();
        Add(_renderer);
        Add(_uiRoot);
        RendererList.UpdateLists();
    }

    public override void End()
    {
        base.End();
        _uiRoot.RemoveSelf();
    }
}