using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Cosmos.Kernel.System.Timers;
using SGOS_G3.GUI.Internal;
using SGOS_G3.Resources;
using System.Drawing;

namespace SGOS_G3.GUI
{
    internal sealed class KernelGraphics
    {
        private const int s_taskbar_len = 30;
        private const int s_mouse_tck_delay = 16;

        private readonly Thread m_drawingTask;
        private readonly Canvas m_backgroundLayer;
        private readonly Canvas m_screenCanvas = Canvas.GetFullScreen();
        private Bitmap? m_lastMouseRegion;
        private int m_mouseX;
        private int m_mouseY;
        private GraphicsState m_gstate;
        private KernelState m_state;
        private bool m_mouseControlled;
        private bool m_thrown;
        private OverridingKernelGraphicObject? m_overridingObject;

        internal bool IsOverriden => m_overridingObject is not null;

        internal KernelState State => m_state;

        internal KernelGraphics()
        {
            m_drawingTask = new Thread(DrawLoop);
            m_backgroundLayer = new(m_screenCanvas.Width, m_screenCanvas.Height);

            WindowManager.Initialize(m_backgroundLayer);
        }

        internal void Override(OverridingKernelGraphicObject obj, bool allowMouse)
        {
            m_gstate = GraphicsState.Overriden;
            m_overridingObject = obj;
            m_mouseControlled = !allowMouse;
        }

        internal void ReleaseOverride()
        {
            m_overridingObject = null;
        }

        internal void AllowMainKernel()
        {
            m_gstate = GraphicsState.Normal;
        }

        internal StatusCode StartLoop()
        {
            if (m_state == KernelState.Running)
            {
                // If this gets called from another thread, be safe
                // and avoid a possible deadlock.
                return StatusCode.Success;
            }

            m_state = KernelState.Running;
            m_drawingTask.Start();
            return StatusCode.Success;
        }

        private void DrawLoop()
        {
            int cvw = m_screenCanvas.Width;
            int cvh = m_screenCanvas.Height;
            uint vsyncRate = (uint)m_screenCanvas.RefreshRate;

            Canvas screenCanvas = m_screenCanvas;
            MouseManager.SetScreenSize(cvw, cvh);

        x_retry:
            try
            {
                while ((m_state & KernelState.Running) != 0)
                {
                    int x = MouseManager.X;
                    int y = MouseManager.Y;
                    int mw = Constants.PixelMouseAsset.Width;
                    int mh = Constants.PixelMouseAsset.Height;

                    if (m_lastMouseRegion is not null)
                    {
                        screenCanvas.DrawImage(m_lastMouseRegion, m_mouseX, m_mouseY);
                        m_lastMouseRegion = null;
                    }

                    if (m_gstate == GraphicsState.Overriden)
                    {
                        if (m_overridingObject is null)
                        {
                            continue;
                        }

                        // Canvas is overriden. The underlying object should NOT call Canvas.Display();
                        RenderTickResult rts = m_overridingObject.RenderTick(screenCanvas);
                        if (rts == RenderTickResult.End)
                        {
                            ReleaseOverride();
                        }

                        if (!m_mouseControlled)
                        {
                            m_lastMouseRegion = screenCanvas.GetImage(x, y, mw, mh);
                            screenCanvas.DrawImage(Constants.PixelMouseAsset, x, y);
                        }

                        screenCanvas.Display();

                        if (!m_mouseControlled)
                        {
                            m_mouseX = x;
                            m_mouseY = y;
                        }

                        int scr = MouseManager.ScrollDelta;
                        bool lmb = MouseManager.LeftButton;
                        if (lmb && (m_state & KernelState.LMousePressed) == 0)
                        {
                            m_state |= KernelState.LMousePressed;
                        }

                        if (!lmb && (m_state & KernelState.LMousePressed) != 0)
                        {
                            m_overridingObject.OnLeftMouseClick();
                            m_state &= ~KernelState.LMousePressed;
                        }

                        if (scr != 0)
                        {
                            m_overridingObject.OnMouseScroll(scr);
                            MouseManager.ResetScrollDelta();
                        }

                        TimerManager.Wait(1000 / vsyncRate);
                        continue;
                    }

                    screenCanvas.Clear(); // Background refresh

                    WindowManager.DrawAllWindows();
                    screenCanvas.DrawFilledRectangle(Color.White, 0, cvh - s_taskbar_len, cvw, s_taskbar_len);

                    m_lastMouseRegion = screenCanvas.GetImage(x, y, mw, mh);
                    screenCanvas.DrawImage(Constants.PixelMouseAsset, x, y);
                    screenCanvas.Display();

                    m_mouseX = x;
                    m_mouseY = y;
                    TimerManager.Wait(1000 / vsyncRate);
                }
            }
            catch (Exception ex)
            {
                if (m_thrown)
                {
                    // The screen of death should not throw. If it does, just get out.
                    return;
                }

                m_thrown = true;
                Override(new ScreenOfDeath(ex), false);
                goto x_retry;
            }

            return;
        }

        internal void StopLoop()
        {
            m_state = KernelState.Success;
        }
    }

    internal enum GraphicsState : byte
    {
        None,
        Normal,
        Overriden
    }

    internal enum RenderTickResult : byte
    {
        None,
        Animating,
        Continue,
        End
    }

    [Flags]
    internal enum KernelState : byte
    {
        Success,
        Running,
        Fault,
        LMousePressed = 4,
        RMousePressed = 8,
    }

    internal enum StatusCode : byte
    {
        Success,
        ResourceNotFound,
    }
}
