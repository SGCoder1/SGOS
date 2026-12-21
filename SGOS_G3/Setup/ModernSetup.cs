using Cosmos.Extensions;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Timers;
using SGOS_G3.GUI;
using SGOS_G3.GUI.Internal;
using SGOS_G3.Resources;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text;

namespace SGOS_G3.Setup
{
    internal sealed class ModernSetup : OverridingKernelGraphicObject
    {
        private const int OpacityIncrement = 30;
        private _FrameState m_internalState;
        private readonly Canvas m_canvas;
        private readonly Color m_background = Color.DarkCyan;

        internal ModernSetup(Canvas canvas) => m_canvas = canvas;

        internal override void RenderTick()
        {
            if (m_internalState.lstate is _RenderState.FadingIn or _RenderState.FadingOut)
            {
                m_canvas.DrawFilledRectangle(m_background, 0, 0, m_canvas.Width, m_canvas.Height, m_internalState.opacity);
                return;
            }


            throw new NotImplementedException();
        }

        internal void Execute()
        {
            AnimateBackground(RenderAction.FadeIn);

            m_canvas.DrawString("Welcome", PCScreenFont.DefaultFont, Color.White, (m_canvas.Width / 2) - 50, 40);
            m_canvas.Display();
        }

        private void AnimateBackground(RenderAction action)
        {
            m_internalState.lstate = _RenderState.FadingIn;
            m_internalState.opacity = 0;

            while (m_internalState.opacity <= 255)
            {

            }

            for (int opacity = 0; opacity <= 255; opacity += 30)
            {
                m_canvas.DrawFilledRectangle(m_background, 0, 0, m_canvas.Width, m_canvas.Height, opacity);
                m_canvas.Display();
                TimerManager.Wait(1000 / 60);
            }
        }

        private enum _RenderState
        {
            None,
            FadingIn,
            FadingOut,
        }

        private struct _FrameState
        {
            internal int opacity;
            internal _RenderState lstate;
        }
    }
}
