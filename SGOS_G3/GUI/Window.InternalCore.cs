using SGOS_G3.GUI.Internal;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace SGOS_G3.GUI
{
    partial class Window
    {
        private void SetNameInternal(string name)
        {
            if (!WindowManager.SetName(GetHashCode(), name))
            {
                throw new InvalidOperationException("Unable to set name of the window.");
            }
        }
                
        private void SetPositionInternal(Point point)
        {
            if (!WindowManager.SetLocation(GetHashCode(), point))
            {
                throw new InvalidOperationException("Unable to set location of the window.");
            }
        }
        
        private void SetSizeInternal(Size size)
        {
            if (!WindowManager.SetSize(GetHashCode(), size))
            {
                throw new InvalidOperationException("Unable to set size of the window.");
            }
        }
        
        private void SetVisibilityInternal(bool visible)
        {
            if (!WindowManager.SetVisibility(GetHashCode(), visible))
            {
                throw new InvalidOperationException("Unable to set visibility of the window.");
            }
        }
    }
}
