using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using SGOS_G3.Resources;
using System.Drawing;

namespace SGOS_G3.GUI.Internal
{
    internal static class WindowManager
    {
        private static Font? m_mainFont;
        private static Canvas? m_graphics;

        private static List<WindowObjectData>? m_windows;

        internal static void Initialize()
        {
            // Be chunky unless element size pressures the GC
            m_windows = [];
            m_windows.EnsureCapacity(40);
            m_mainFont = PCScreenFont.LoadFont(ImageResources.Spleen6x12);
            m_graphics = Canvas.GetFullScreen();
        }

        internal static bool RegisterWindow(WindowObjectBase obj)
        {
            if (m_windows is null || m_windows.Count >= 40)
            {
                return false;
            }

            m_windows.Add(CreateObject(obj));
            return true;
        }

        internal static bool DrawAllWindows()
        {
            // This function **should be** called right after background management to avoid weird graphics.
            if (m_graphics is null || m_windows is null || m_mainFont is null)
            {
                return false;
            }

            for (int i = 0; i < m_windows.Count; i++)
            {
                WindowObjectData window = m_windows[i];
                if (window.hidden)
                {
                    continue;
                }

                Point wndPt = window.rectangle.Location;
                Size wndSz = window.rectangle.Size;
                m_graphics.DrawFilledRectangle(Color.White, wndPt.X, wndPt.Y, window.rectangle.Width, window.rectangle.Height);
                m_graphics.DrawFilledRectangle(Color.Red, (wndPt.X + wndSz.Width) - 25, wndPt.Y, 25, 15);
                m_graphics.DrawString(window.name, m_mainFont, Color.Black, wndPt.X + 2, wndPt.Y + 3);
            }

            return true;
        }

        internal static bool SetName(int hash, string name)
        {
            if (m_windows is null)
            {
                return false;
            }

            for (int i = 0; i < m_windows.Count; i++)
            {
                WindowObjectData data = m_windows[i];
                if (data.hashIdentifier == hash)
                {
                    data.name = name;
                    m_windows[i] = data;
                    return true;
                }
            }

            return false;
        }

        internal static bool SetLocation(int hash, Point point)
        {
            if (m_windows is null)
            {
                return false;
            }

            for (int i = 0; i < m_windows.Count; i++)
            {
                WindowObjectData data = m_windows[i];
                if (data.hashIdentifier == hash)
                {
                    data.rectangle.Location = point;
                    m_windows[i] = data;
                    return true;
                }
            }

            return false;
        }

        internal static bool SetSize(int hash, Size size)
        {
            if (m_windows is null)
            {
                return false;
            }

            for (int i = 0; i < m_windows.Count; i++)
            {
                WindowObjectData data = m_windows[i];
                if (data.hashIdentifier == hash)
                {
                    data.rectangle.Size = size;
                    m_windows[i] = data;
                    return true;
                }
            }

            return false;
        }

        internal static bool SetVisibility(int hash, bool visible)
        {
            if (m_windows is null)
            {
                return false;
            }

            for (int i = 0; i < m_windows.Count; i++)
            {
                WindowObjectData data = m_windows[i];
                if (data.hashIdentifier == hash)
                {
                    data.hidden = !visible;
                    m_windows[i] = data;
                    return true;
                }
            }

            return false;
        }

        internal static bool UnregisterWindow(int hash)
        {
            if (m_windows is null)
            {
                return false;
            }

            for (int i = 0; i < m_windows.Count; i++)
            {
                if (m_windows[i].hashIdentifier == hash)
                {
                    m_windows.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        private static WindowObjectData CreateObject(WindowObjectBase obj)
        {
            WindowObjectData data = default;
            data.name = obj.Name;
            data.rectangle = new(obj.Position, obj.Size);
            data.hashIdentifier = obj.GetHashCode();
            return data;
        }
    }

    internal struct WindowObjectData
    {
        internal string name;
        internal int hashIdentifier;
        internal Rectangle rectangle;
        internal bool hidden;
        // TODO: Add the window's elements here
    }
}
