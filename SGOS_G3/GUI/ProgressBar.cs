using Cosmos.Extensions;
using Cosmos.Kernel.System.Graphics;
using System.Diagnostics;
using System.Drawing;

namespace SGOS_G3.GUI
{
    internal sealed partial class ProgressBar
    {
        private const int BorderRadius = 10;
        private const int Height = 20;
        private readonly Canvas m_canvas;
        private bool m_indeterminableLoop;
        private _FrameState m_internalState;
        private Stopwatch m_idWatch;
        private Stopwatch m_fdWatch;

        internal int Progress
        {
            get;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }

                if (value > 100)
                {
                    value = 100;
                }

                field = value;
            }
        }

        internal int Width
        {
            get;
            set
            {
                if (value < 80)
                {
                    value = 80;
                }

                field = value;
            }
        }

        internal RenderAction RenderingAction { get; set; }

        internal bool IsIndeterminable { get; set; }

        internal bool IsInverted { get; set; }

        internal Point Location { get; set; }

        internal ProgressBar(Canvas canvas)
        {
            m_canvas = canvas;
            m_fdWatch = new();
            m_idWatch = new();
        }

        internal void Clear()
        {
            m_canvas.DrawFilledRectangle(Color.Black, Location.X, Location.Y, Width + 20, Height + 20);
        }

        internal void RenderTick()
        {
            int x = Location.X;
            int y = Location.Y;
            int width = Width;
            int pixelsToDraw = (int)((double)(Progress / 100) * width);

            if (IsIndeterminable)
            {
                if (!m_indeterminableLoop)
                {
                    CaptureState();
                }

                m_idWatch.Start();
                m_indeterminableLoop = true;
                IndeterminableRenderTick();
                return;
            }

            if (m_indeterminableLoop)
            {
                m_idWatch.Stop();
                if ((RenderingAction & RenderAction.FadeOut) != 0 && m_internalState.opacity <= 0)
                {
                    if (m_internalState.opacity <= 0)
                    {
                        Clear();
                        m_fdWatch.Stop();
                        m_indeterminableLoop = false;
                        return;
                    }

                    m_fdWatch.Start();
                    FadeOutRenderTick();
                    return;
                }

                m_indeterminableLoop = false;
            }

            //if (IsIndeterminable)
            //{
            //    // To avoid choking the current thread, create a background thread (Task in this case)
            //    // and keep the loop aside.
            //    Task t = new(IndeterminableLoop);
            //    t.Start();
            //    return;
            //}

            const int borderRadius = 10;
            Color color = IsInverted ? Color.White : Color.Black;

            Clear();
            m_canvas.DrawFilledRoundedRectangle(color, x + 6, y + 6, pixelsToDraw, Height - (borderRadius + 4), borderRadius - 4);
            m_canvas.DrawRoundedRectangle(color, x, y, width, Height, borderRadius);
        }

        private void IndeterminableLoop()
        {
            if (m_indeterminableLoop)
            {
                return;
            }

            const int maxVisiblePixels = 50;
            const int animationSpeed = 200; // Pixels per second
            const int borderRadius = 10;

            int x = Location.X;
            int y = Location.Y;
            int width = Width;
            int fillxBase = x + 6;
            int fillX = fillxBase;
            int pixelsToDraw = 0;
            int endX = width - 12;
            byte opacity = 0;
            RenderAction action = RenderingAction;

            if (action == RenderAction.None)
            {
                opacity = 255;
            }

            LoopState state = LoopState.Begin;
            Stopwatch stopwatch = Stopwatch.StartNew();

            m_indeterminableLoop = true;
            while (IsIndeterminable)
            {
                int maxOffset = Math.Max(0, width - 6);
                int elapsed = (int)stopwatch.ElapsedMilliseconds;
                int loopDuration = (maxOffset + maxVisiblePixels) * 1000 / animationSpeed;
                int animationPosition = (elapsed * animationSpeed / 1000) % loopDuration;
                Color color = IsInverted ? Color.White : Color.Black;

                if ((action & RenderAction.FadeIn) != 0)
                {
                    color = Color.FromArgb(opacity, color.R, color.G, color.B);
                }

                pixelsToDraw = Math.Min(animationPosition, maxVisiblePixels);

                fillX = fillxBase;
                if (animationPosition >= maxVisiblePixels)
                {
                    fillX = fillxBase + (animationPosition - maxVisiblePixels);
                }

                if (animationPosition >= endX)
                {
                    // Shrink at the end
                    state = LoopState.End;
                    pixelsToDraw = maxVisiblePixels - (animationPosition - endX);
                }

                if (state == LoopState.End && pixelsToDraw <= 0)
                {
                    // After shrinking, restart
                    stopwatch.Restart();
                }

                m_canvas.DrawFilledRectangle(Color.Black, x, y, width + 20, Height + 20);
                m_canvas.DrawFilledRoundedRectangle(color, fillX, y + 6, pixelsToDraw, Height - (borderRadius + 4), borderRadius - 4);
                m_canvas.DrawRoundedRectangle(color, x, y, width, Height, borderRadius);
                // m_canvas.Display();  Wait until partial flushing exists.

                if ((action & RenderAction.FadeIn) != 0 && opacity < 255)
                {
                    opacity++;
                }
            }

            stopwatch.Restart();
            if ((RenderingAction & RenderAction.FadeOut) != 0)
            {
                while (true)
                {
                    int elapsed = (int)stopwatch.ElapsedMilliseconds;
                    int percentage = (int)(elapsed * 100.0 / 300);
                    int targetOpacity = (100 - (percentage / 100)) * 255;

                    Color color = IsInverted ? Color.White : Color.Black;
                    color = Color.FromArgb(targetOpacity, color);

                    if (targetOpacity <= 0)
                    {
                        break;
                    }

                    m_canvas.DrawFilledRectangle(Color.Black, x, y, width + 20, Height + 20);
                    m_canvas.DrawFilledRoundedRectangle(color, fillX, y + 6, pixelsToDraw, Height - (borderRadius + 4), borderRadius - 4);
                    m_canvas.DrawRoundedRectangle(color, x, y, width, Height, borderRadius);
                }
            }

            m_indeterminableLoop = false;
        }

        private void IndeterminableRenderTick()
        {
            const int maxVisiblePixels = 50;
            const int animationSpeed = 200; // Pixels per second

            int x = m_internalState.capturedX;
            int y = m_internalState.capturedY;
            int w = m_internalState.capturedW;
            int fillxBase = x + 6;
            int endX = w - 12;
            byte opacity = 0;

            RenderAction action = RenderingAction;
            LoopState state = LoopState.Begin;

            int maxOffset = Math.Max(0, w - 6);
            int elapsed = (int)m_idWatch.ElapsedMilliseconds;
            int loopDuration = (maxOffset + maxVisiblePixels) * 1000 / animationSpeed;
            int animationPosition = (elapsed * animationSpeed / 1000) % loopDuration;
            Color color = IsInverted ? Color.White : Color.Black;

            if (action == RenderAction.None)
            {
                opacity = 255;
            }

            if ((action & RenderAction.FadeIn) != 0)
            {
                color = Color.FromArgb(opacity, color.R, color.G, color.B);
            }

            int pixelsToDraw = Math.Min(animationPosition, maxVisiblePixels);

            int fillX = fillxBase;
            if (animationPosition >= maxVisiblePixels)
            {
                fillX = fillxBase + (animationPosition - maxVisiblePixels);
            }

            if (animationPosition >= endX)
            {
                // Shrink at the end
                state = LoopState.End;
                pixelsToDraw = maxVisiblePixels - (animationPosition - endX);
            }

            if (state == LoopState.End && pixelsToDraw <= 0)
            {
                // After shrinking, restart
                m_idWatch.Restart();
            }

            m_internalState.pixelsToDraw = pixelsToDraw;
            m_internalState.opacity = opacity;
            m_internalState.fillXPos = fillX;

            m_canvas.DrawFilledRectangle(Color.Black, x, y, w + 20, Height + 20);
            m_canvas.DrawFilledRoundedRectangle(color, fillX, y + 6, pixelsToDraw, Height - (BorderRadius + 4), BorderRadius - 4);
            m_canvas.DrawRoundedRectangle(color, x, y, w, Height, BorderRadius);
            // m_canvas.Display();  Wait until partial flushing exists.

            if ((action & RenderAction.FadeIn) != 0 && opacity < 255)
            {
                opacity++;
            }
        }

        private void FadeOutRenderTick()
        {
            int x = m_internalState.capturedX;
            int y = m_internalState.capturedY;
            int width = m_internalState.capturedW;
            int elapsed = (int)m_fdWatch.ElapsedMilliseconds;
            int percentage = (int)(elapsed * 100.0 / 300);
            int targetOpacity = (100 - (percentage / 100)) * 255;

            Color color = IsInverted ? Color.White : Color.Black;
            color = Color.FromArgb(targetOpacity, color);

            m_internalState.opacity = targetOpacity;
            if (targetOpacity <= 0)
            {
                return;
            }

            m_canvas.DrawFilledRectangle(Color.Black, x, y, width + 20, Height + 20);
            m_canvas.DrawFilledRoundedRectangle(color, m_internalState.fillXPos, y + 6, m_internalState.pixelsToDraw, Height - (BorderRadius + 4), BorderRadius - 4);
            m_canvas.DrawRoundedRectangle(color, x, y, width, Height, BorderRadius);
        }

        private void CaptureState()
        {
            m_internalState.capturedX = Location.X;
            m_internalState.capturedY = Location.Y;
            m_internalState.capturedW = Width;
        }

        private enum LoopState : byte
        {
            None,
            Begin,
            Middle,
            End
        }
    }

    [Flags]
    internal enum RenderAction : byte
    {
        None,       // Do nothing when rendering a graphical object
        FadeIn,     // Fade in when rendering a graphical object
        FadeOut,    // Fade out when rendering a graphical object
    }
}
