using Celeste;
using Client.Frontend.Core;
using Monocle;

namespace Client.Frontend;

public class FrontendScene : Scene
{
    public static FrontendScene Instance { get; private set; }

    private readonly UIRoot _uiRoot = [];
    private readonly HudRenderer _hudRenderer = new();

    public string ModDirectory { get; private set; } = null;

    public FrontendScene(string modDirectory)
    {
        Instance = this;
        ModDirectory = modDirectory;
    }

    public void AddChild(UIElement child) => _uiRoot.AddChild(child);
    public void RemoveChild(UIElement child) => _uiRoot.RemoveChild(child);

    public override void Begin()
    {
        base.Begin();
        Add(_hudRenderer);
        Add(_uiRoot);
        RendererList.UpdateLists();
    }

    public override void End()
    {
        base.End();
        _uiRoot.RemoveSelf();
    }
}