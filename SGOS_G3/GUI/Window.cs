using SGOS_G3.GUI.Internal;
using System.Drawing;

namespace SGOS_G3.GUI
{
    internal sealed partial class Window : WindowObjectBase
    {
        internal override bool Visible { get; set { field = value; SetVisibilityInternal(value); } }

        internal override string Name { get; set { field = value; SetNameInternal(value); } } = "Sample Window";

        internal override Point Position { get; set { field = value; SetPositionInternal(value); } }

        internal override Size Size
        {
            get;
            set
            {
                if (value.Width < 120)
                {
                    value.Width = 120;
                }

                if (value.Height < 85)
                {
                    value.Height = 85;
                }

                SetSizeInternal(value);
                field = value; 
            }
        }

        internal Window()
        {
            if (!WindowManager.RegisterWindow(this))
            {
                throw new InvalidOperationException("Unable to create a window.");
            }
        }

        internal override void Dispose()
        {
            WindowManager.UnregisterWindow(GetHashCode());
        }
    }
}
