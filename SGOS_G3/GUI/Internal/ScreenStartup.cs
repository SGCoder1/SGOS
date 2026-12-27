using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using System.Diagnostics;

namespace SGOS_G3.GUI.Internal
{
    internal sealed class ScreenStartup : OverridingKernelGraphicObject
    {
        private Stopwatch m_watch;
        private bool m_displayedLogo;
        private _RenderState m_state;
        private ProgressBar? m_prBar;

        internal ScreenStartup()
        {
            m_watch = new();
            m_state = _RenderState.Initial;
        }

        internal override RenderTickResult RenderTick(Canvas canvas)
        {
            if (m_state == _RenderState.Initial)
            {
                m_watch.Start();
                m_state = _RenderState.Waiting;
                return RenderTickResult.Continue;
            }

            if (m_state == _RenderState.Waiting)
            {
                if (!m_displayedLogo)
                {
                    if (m_watch.ElapsedMilliseconds >= 1500)
                    {
                        canvas.Clear();
                        canvas.DrawImage(Constants.CosmosLogoAsset, 145, 64, 960, 300);
                        
                        m_watch.Restart();
                        m_displayedLogo = true;
                    }

                    return RenderTickResult.Continue;
                }

                if (m_watch.ElapsedMilliseconds >= 1050)
                {
                    m_prBar = new(canvas) { IsInverted = true, Location = new(350, canvas.Height - 80), Width = 600, IsIndeterminable = true };
                    m_state = _RenderState.Animating;   
                    m_watch.Restart();
                    return RenderTickResult.Continue;
                }

                return RenderTickResult.Continue;
            }

            if (m_state == _RenderState.Animating)
            {
                if (m_prBar is null)
                {
                    throw new InvalidOperationException("Progress bar should have been initialized.");
                }

                if (m_watch.ElapsedMilliseconds >= 6000)
                {
                    m_watch.Reset();
                    m_prBar.IsIndeterminable = false;
                    m_state = _RenderState.Fading;
                    return RenderTickResult.Continue;
                }

                m_prBar.RenderTick();
                return RenderTickResult.Continue;
            }

            return RenderTickResult.End;
        }

        private enum _RenderState
        {
            None,
            Initial,
            Waiting,
            Animating,
            Fading
        }
    }
}
