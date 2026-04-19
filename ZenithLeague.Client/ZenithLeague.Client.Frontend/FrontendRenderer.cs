using Celeste;
using Client.Frontend.Core;
using Microsoft.Xna.Framework.Graphics;
using Monocle;

namespace Client.Frontend;

public class FrontendRenderer : HiresRenderer
{
    private readonly UIRoot _uiRoot;

    public FrontendRenderer(UIRoot uiRoot)
    {
        _uiRoot = uiRoot;
    }

    public override void RenderContent(Scene scene)
    {
        BeginRender(sampler: SamplerState.LinearClamp);
        _uiRoot.Render();
        EndRender();
    }
}