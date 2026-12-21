using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using SGOS_G3.GUI.Internal;
using SGOS_G3.Resources;
using System.Drawing;

namespace SGOS_G3.GUI
{
    internal sealed class KernelGraphics
    {
        private Thread m_drawingTask;
        private readonly Png m_mouse;
        private const int s_taskbar_len = 30;
        private bool m_loop;
        private GraphicsState m_state;
        private OverridingKernelGraphicObject? m_overridingObject;

        internal KernelGraphics()
        {
            m_mouse = new(ImageResources.PixelMouse);
            m_drawingTask = new Thread(DrawLoop);
        }

        internal void Override(OverridingKernelGraphicObject obj)
        {
            m_state = GraphicsState.Overriden;
            m_overridingObject = obj;
        }

        internal void ReleaseOverride()
        {
            m_state = GraphicsState.Normal;
            m_overridingObject = null;
        }

        internal StatusCode StartLoop()
        {
            if (m_loop)
            {
                // If this gets called from another thread, be safe
                // and avoid a possible deadlock.
                return StatusCode.Success;
            }

            if (m_mouse is null)
            {
                return StatusCode.ResourceNotFound;
            }

            m_drawingTask.Start();
            return StatusCode.Success;
        }

        private void DrawLoop()
        {
            m_loop = true;

            Canvas envCanvas = Canvas.GetFullScreen();

            while (m_loop)
            {
                if (m_overridingObject is not null)
                {
                    // Avoid drawing to allow the overriding object with the canvas.
                    continue;
                }

                envCanvas.Clear();

                WindowManager.DrawAllWindows();

                envCanvas.DrawImage(m_mouse, MouseManager.X, MouseManager.Y);
                envCanvas.DrawFilledRectangle(Color.White, 0, envCanvas.Height - s_taskbar_len, envCanvas.Width, s_taskbar_len);
                envCanvas.Display();
            }

            return;
        }

        internal void StopLoop()
        {
            m_loop = false;
        }
    }

    internal enum GraphicsState
    {
        None,
        Normal,
        Overriden
    }

    internal enum StatusCode
    {
        Success,
        ResourceNotFound,
    }
}
