using Cosmos.Kernel.System.Input;
using System.Drawing;

namespace SGOS_G3.GUI
{
    internal abstract class GraphicalObject
    {
        internal bool IsHovered
        {
            get
            {
                int mx = MouseManager.X;
                int my = MouseManager.Y;
                int x = this.Location.X;
                int y = this.Location.Y;
                int w = this.Size.Width;
                int h = this.Size.Height;

                return mx >= x && mx < x + w && my >= y && my < y + h;
            }
        }

        internal abstract bool IsRendered { get; }

        internal abstract Point Location { get; set; }

        internal abstract Size Size { get; set; }

        internal abstract Color ObjectColor { get; set; }

        internal abstract void Clear();

        internal abstract void Render();
    }
}
