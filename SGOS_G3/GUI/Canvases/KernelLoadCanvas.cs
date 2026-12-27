using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Timers;
using SGOS_G3.Resources;
using System.Diagnostics;
using System.Drawing;

namespace SGOS_G3.GUI.Canvases
{
    internal sealed class KernelLoadCanvas
    {
        private static Png s_cosmos_icon = new(Constants.StartLogoAssetPath);
        private static Png s_cosmos_full = new(Constants.CosmosLogoAssetPath);

        private Canvas m_canvas;

        internal KernelLoadCanvas(Canvas canvas) => m_canvas = canvas;

        internal void Render()
        {
            // This is going to need something more sophisticated...

            TimerManager.Wait(1500);
            m_canvas.Clear();
            m_canvas.DrawImage(s_cosmos_full, 145, 64, 960, 300);
            m_canvas.Display();

            TimerManager.Wait(1050);
            LoadingProgressBarThread();
            LogoFadeOut();
        }

        private void LoadingProgressBarThread()
        {
            ProgressBar prog = new(m_canvas) { IsInverted = true, Location = new(350, m_canvas.Height - 80), Width = 600, IsIndeterminable = true };
            Stopwatch sw = Stopwatch.StartNew();

            const int FRAME_INTERVAL = 1 / 80; // Approximately 80 FPS
            long nextFrame = 0;
            while (sw.ElapsedMilliseconds < 6000)
            {
                long elapsed = sw.ElapsedMilliseconds;

                if (elapsed < nextFrame)
                {
                    TimerManager.Wait((uint)(nextFrame - elapsed));
                    continue;
                }

                nextFrame += FRAME_INTERVAL;
                prog.RenderTick();
                m_canvas.Display();
            }

            prog.IsIndeterminable = false;
            prog.Clear();
            m_canvas.Display();
        }

        private void LogoFadeOut()
        {
            for (int opacity = 255; opacity >= 0; opacity -= 30)
            {
                if (opacity < 0)
                {
                    opacity = 0;
                }

                m_canvas.DrawFilledRectangle(Color.Black, 145, 64, 960, 300);
                m_canvas.DrawImage(s_cosmos_full, 145, 64, 960, 300, (byte)opacity);
                m_canvas.Display();
            }

            m_canvas.DrawFilledRectangle(Color.Black, 145, 64, 960, 300);
            m_canvas.Display();
        }
    }
}
