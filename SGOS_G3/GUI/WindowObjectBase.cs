using System.Drawing;

namespace SGOS_G3.GUI
{
    internal abstract class WindowObjectBase : IDisposable
    {
        internal abstract Point Position { get; set; }

        internal abstract Size Size { get; set; }

        internal abstract string Name { get; set; }

        internal abstract bool Visible { get; set; }

        internal abstract void Dispose();

        internal void SetPosition(int x, int y) => this.Position = new Point(x, y);

        internal void SetSize(int w, int h) => this.Size = new Size(w, h);

        void IDisposable.Dispose() => this.Dispose();
    }
}
