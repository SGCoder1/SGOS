using Cosmos.Extensions;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Timers;
using SGOS_G3.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Drawing;
using System.Text;

namespace SGOS_G3.GUI.Canvases
{
    internal sealed class KernelLoadCanvas
    {
        private static Png s_cosmos_icon = new(ImageResources.SmallCosmosLogo);
        private static Png s_cosmos_full = new(ImageResources.FullCosmosLogo);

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
            Task t = new(LoadingProgressBarThread);
            t.Start();
            t.Wait();

            m_canvas.DrawRectangle(Color.Black, 145, 64, 960, 300);
            m_canvas.Display();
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
    }
}
