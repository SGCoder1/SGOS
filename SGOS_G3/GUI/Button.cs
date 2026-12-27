using Cosmos.Extensions;
using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Graphics.Rendering3D;
using Cosmos.Kernel.System.Input;
using System.Drawing;

namespace SGOS_G3.GUI
{
    internal sealed class Button : ClippableGraphicalObject
    {
        private int m_clipDownPx;
        private bool m_clipChanged;
        private bool m_dirty;
        private bool m_rendered;
        private bool m_hovered;
        private Point m_oldLocation;
        private Size m_oldSize;
        private Canvas m_cache;
        private Canvas m_canvas;

        internal event EventHandler? Click;

        internal string Text { get; set; }

        internal override bool IsRendered => m_rendered;

        internal override Point Location
        {
            get;
            set
            {
                m_dirty = true;
                m_oldLocation = field;
                field = value;
            }
        }

        internal override Size Size
        {
            get; set
            {
                m_cache = new(value.Width, value.Height);
                m_dirty = true;
                field = value;
            }
        }

        internal override Color ObjectColor { get; set; }

        internal Color BackgroundColor { get; set; }

        internal Font Font
        {
            get;
            set
            {
                m_dirty = true;
                field = value;
            }
        }

        internal int FontSize
        {
            get;
            set
            {
                m_dirty = true; 
                field = value;
            }
        }

        internal Button(Canvas canvas)
        {
            m_cache = new(100, 50);
            m_canvas = canvas;
            Text = "Button";
            Size = new Size(100, 50);
            BackgroundColor = Color.Black;
            ObjectColor = Color.LightGray;
            Font = PCScreenFont.DefaultFont;
            FontSize = 16;
        }

        internal override void Clear()
        {
            Point location = m_oldLocation != default ? m_oldLocation : Location;
            Size size = m_oldSize != default ? m_oldSize : Size;

            m_rendered = false;
            m_oldLocation = default;
            m_oldSize = default;
            m_cache.Clear(BackgroundColor);
            m_canvas.DrawFilledRectangle(BackgroundColor, location.X, location.Y, size.Width, size.Height);
        }

        internal override void ClipDown(int pixels)
        {
            if (pixels == 0)
            {
                return;
            }

            m_dirty = true;
            m_clipChanged = true;

            int h = Size.Height;
            if (m_clipDownPx + pixels > h)
            {
                m_clipDownPx = h;
                return;
            }

            m_clipDownPx += pixels;
        }

        internal override void ClipUp(int pixels)
        {
            if (pixels == 0)
            {
                return;
            }

            m_dirty = true;
            m_clipChanged = true;

            if (m_clipDownPx - pixels < 0)
            {
                m_clipDownPx = 0;
                return;
            }

            m_clipDownPx -= pixels;
        }

        internal void ClearClickEvent()
        {
            Click = null;
        }

        internal override void Render()
        {
            if (m_oldLocation != default || m_clipChanged)
            {
                Clear();
                m_clipChanged = false;
            }

            if (m_dirty || m_hovered != IsHovered)
            {
                InternalRender();
            }

            m_canvas.DrawCanvas(m_cache, Location.X, Location.Y);
            m_rendered = true;
        }

        internal override void ResetClip()
        {
            if (m_clipDownPx != 0)
            {
                m_clipChanged = true;
                m_dirty = true;
            }

            m_clipDownPx = 0;
        }

        private void InternalRender()
        {
            int x = Location.X;
            int y = Location.Y;
            int w = Size.Width;
            int h = Size.Height;
            int vBtnX = Math.Max(20, w / 8);
            int vBtnY = Math.Max(10, h / 4);
            Color color = ObjectColor;

            m_cache.DrawFilledRectangle(color, 0, 0, w, h - m_clipDownPx);

            Font font = Font;
            if (font is TrueTypeFont ttf)
            {
                int fontSize = FontSize;
                string text = Text;
                int textX = (w / 2) - (ttf.MeasureString(text, fontSize) / 2);
                int textY = (h / 2) - (ttf.GetLineHeight(fontSize) / 2);

                m_cache.DrawString(text, ttf, fontSize, color.Invert(), textX, textY - m_clipDownPx);
            }
            else
            {
                string text = Text;
                int textX = (w / 2) - (font.MeasureString(text) / 2);
                int textY = (h / 2) - (font.GetLineHeight() / 2);
                m_cache.DrawString(Text, font, color.Invert(), textX, textY - m_clipDownPx);
            }
            
            m_hovered = IsHovered;
            if (m_hovered)
            {
                int btnDarkenChunk = 5;
                int darkenClipChunk = btnDarkenChunk - m_clipDownPx;

                Color darken = color.Darken(45);

                // top line rectangle
                m_cache.DrawFilledRectangle(darken, 0, 0, w, darkenClipChunk);

                // bottom line rectangle
                m_cache.DrawFilledRectangle(darken, 0, h - darkenClipChunk, w, darkenClipChunk);

                // left line rectangle
                m_cache.DrawFilledRectangle(darken, 0, 0, btnDarkenChunk, h - m_clipDownPx);

                // right line rectangle
                m_cache.DrawFilledRectangle(darken, w - btnDarkenChunk, 0, btnDarkenChunk - m_clipDownPx, h);

                m_hovered = true;
            }

            m_dirty = false;
        }

        internal void CheckAndInvokeClick()
        {
            if (IsHovered)
            {
                Click?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
