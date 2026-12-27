using Cosmos.Executable.ELF.StandardLibrary;
using Cosmos.Kernel.System.Graphics;
using System.Runtime.InteropServices;

namespace SGOS_G3
{
    internal sealed class KernelNativeBridge : InteropBridge
    {
        protected override unsafe NativeWindow* CreateWindow(int width, int height)
        {
            throw new NotImplementedException();
        }

        protected override unsafe void DestroyWindow(NativeWindow* window)
        {
            throw new NotImplementedException();
        }

        protected override unsafe GCHandle<Canvas> GetCanvasFromWindow(NativeWindow* window)
        {
            throw new NotImplementedException();
        }

        protected override unsafe byte* GetUtf8StringFromWindow(NativeWindow* window)
        {
            throw new NotImplementedException();
        }

        protected override unsafe int GetWindowSize(NativeWindow* window, ref int width, ref int height)
        {
            throw new NotImplementedException();
        }

        protected override unsafe void SetUtf8StringForWindow(NativeWindow* window, byte* name)
        {
            throw new NotImplementedException();
        }

        protected override unsafe int SetWindowSize(NativeWindow* window, int width, int height)
        {
            throw new NotImplementedException();
        }

        protected override unsafe void SetWindowVisibility(NativeWindow* window, bool visible)
        {
            throw new NotImplementedException();
        }
    }
}
