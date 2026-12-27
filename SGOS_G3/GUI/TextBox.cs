using Cosmos.Extensions;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System.Drawing;
using System.Runtime.InteropServices;

namespace SGOS_G3.GUI
{
    internal sealed class TextBox : GraphicalObject
    {
        private readonly List<char> m_text;
        private bool m_rendered;
        private bool m_dirty;
        private Canvas m_cache;
        private readonly Canvas m_canvas;

        internal int Position
        {
            get; set
            {
                if (value >= m_text.Count)
                {
                    value = m_text.Count - 1;
                }

                if (value < 0)
                {
                    value = 0;
                }

                field = value;
            }
        }

        internal bool MultiLine { get; }

        internal TextBoxCharTypes AllowCharTypes
        {
            get;
            set
            {
                m_dirty = true;
                field = value;
            }
        }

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

        internal override Size Size
        {
            get;
            set
            {
                if (!MultiLine)
                {
                    value.Height = 50;
                }

                m_dirty = true;
                m_cache = new(value.Width, value.Height);
                field = value;
            }
        }

        internal override Point Location
        {
            get; set
            {
                m_dirty = true;
                field = value;
            }
        }

        internal override Color ObjectColor { get; set; }

        internal override bool IsRendered => m_rendered;

        internal Color BackgroundColor { get; set; }

        internal TextBox(Canvas canvas)
        {
            m_text = [];
            m_canvas = canvas;
            m_cache = new(200, 50);
            Size = new(200, 50);
            Font = PCScreenFont.DefaultFont;
            FontSize = 16;
        }

        internal override void Clear()
        {
            m_cache.Clear();
            m_canvas.DrawFilledRectangle(BackgroundColor, Location.X, Location.Y, Size.Width, Size.Height);
            m_rendered = false;
        }

        internal override void Render()
        {
            if (m_dirty)
            {
                RenderInternal();
            }

            m_rendered = true;
        }

        private void RenderInternal()
        {
            Font font = Font;

            int w = Size.Width;
            int h = Size.Height;
            int mdx = Math.Min(w / 2, 5);
            int mdy = Math.Min(h / 2, 5);
            int cw = w / font.Width;

            string s = new(CollectionsMarshal.AsSpan(m_text));
            string[] linesToWrite = [s];

            if (font.MeasureString(s) > w)
            {
                linesToWrite = [s.Substring(0, cw)];
                if (MultiLine)
                {
                    // Implement multi-line text handling
                }
            }

            Color color = ObjectColor;
            m_cache.DrawRectangle(color, 0, 0, w, h);

            if (font is TrueTypeFont ttf)
            {
                int fontSize = FontSize;
                int height = ttf.GetLineHeight(fontSize);

                for (int i = 0; i < linesToWrite.Length; i++)
                {
                    m_cache.DrawString(linesToWrite[i], ttf, fontSize, color.Invert(), mdx, mdy + (i * height));
                }
            }
            else
            {
                for (int i = 0; i < linesToWrite.Length; i++)
                {
                    m_cache.DrawString(linesToWrite[i], font, color.Invert(), mdx, mdy + (i * font.Height));
                }
            }

            m_dirty = false;
        }

        internal void InsertChar(char c)
        {
            TextBoxCharTypes allowed = AllowCharTypes;
            if ((allowed & TextBoxCharTypes.Alphabet) == 0 && char.IsLetter(c))
            {
                return;
            }

            if ((allowed & TextBoxCharTypes.Numbers) == 0 && char.IsNumber(c))
            {
                return;
            }

            if ((allowed & TextBoxCharTypes.Symbols) == 0 && !char.IsSymbol(c))
            {
                return;
            }

            m_text.Insert(Position++, c);
            m_dirty = true;
        }

        internal void RemoveChar()
        {
            m_text.RemoveAt(Position--);
            m_dirty = true;
        }
    }

    [Flags]
    internal enum TextBoxCharTypes
    {
        None,
        Alphabet,
        Numbers,
        Symbols = 4,
        AlphaNumerics = Alphabet | Numbers,
        All = Alphabet | Numbers | Symbols,
    }
}
