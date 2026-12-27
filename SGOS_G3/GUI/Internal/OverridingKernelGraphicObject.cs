using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;

namespace SGOS_G3.GUI.Internal
{
    internal abstract class OverridingKernelGraphicObject
    {
        internal abstract RenderTickResult RenderTick(Canvas canvas);

        internal virtual void OnKeyPress(KeyEvent key) { }

        internal virtual void OnLeftMouseClick() { }

        internal virtual void OnMouseScroll(int delta) { }
    }
}
