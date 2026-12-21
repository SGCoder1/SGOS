using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using System.Drawing;
using Sys = Cosmos.Kernel.System;

namespace SGOS.GUI
{
    internal partial class GraphicsBase
    {
        private readonly Canvas canvas;
        private readonly List<(int x, int y, Color color)> savedPixels;
        private int pX, pY;

        internal GraphicsBase()
        {
            canvas = Canvas.GetFullScreen();
            canvas.Clear(Color.Black);

            MouseManager.SetScreenSize(this.canvas.Width, this.canvas.Height);

            pX = 3;
            pY = 3;
            savedPixels = [];
        }

        internal void HandleInput()
        {
            if (this.pX != MouseManager.X && this.pY != MouseManager.Y)
            {
                if (MouseManager.X < 2 || MouseManager.Y < 2 || MouseManager.X > (MouseManager.ScreenWidth - 2) || MouseManager.Y > (MouseManager.ScreenHeight - 2))
                    return;

                pX = MouseManager.X;
                pY = MouseManager.Y;

                // Points for the mouse to be drawn.
                (int X, int Y)[] points =
                [
                    (MouseManager.X, MouseManager.Y),
                    (MouseManager.X +1, MouseManager.Y -1),
                    (MouseManager.X +2, MouseManager.Y -2),
                    (MouseManager.X -1, MouseManager.Y +1),
                    (MouseManager.X -2, MouseManager.Y +2),
                    (MouseManager.X -2, MouseManager.Y +1),
                    (MouseManager.X +1, MouseManager.Y -2),
                    (MouseManager.X -1, MouseManager.Y),
                    (MouseManager.X -2, MouseManager.Y),
                    (MouseManager.X, MouseManager.Y -1),
                    (MouseManager.X, MouseManager.Y -2),
                    (MouseManager.X -1, MouseManager.Y -1),
                    (MouseManager.X -1, MouseManager.Y -2),
                    (MouseManager.X -2, MouseManager.Y -1),
                    (MouseManager.X -2, MouseManager.Y -2),
                    
                    // Cursor Tail
                    (MouseManager.X +1, MouseManager.Y +1),
                    (MouseManager.X +2, MouseManager.Y +2),
                    (MouseManager.X +3, MouseManager.Y +3),
                    (MouseManager.X +4, MouseManager.Y +4),
                    (MouseManager.X, MouseManager.Y +1),
                    (MouseManager.X +1, MouseManager.Y),
                    (MouseManager.X +1, MouseManager.Y +2),
                    (MouseManager.X +2, MouseManager.Y +1),
                    (MouseManager.X +3, MouseManager.Y +2),
                    (MouseManager.X +2, MouseManager.Y +3),
                    (MouseManager.X +4, MouseManager.Y +3),
                    (MouseManager.X +3, MouseManager.Y +4),
                ];

                this.savedPixels.Clear();
                for (int i = 0; i < points.Length; i++)
                {
                    var (x, y) = points[i];
                    savedPixels.Add((x, y, Color.White));
                    canvas.DrawPoint(Color.White, x, y);
                }
            }

            canvas.Display();
        }
    }
}
