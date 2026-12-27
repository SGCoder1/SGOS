using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using System.Drawing;

namespace SGOS_G3.GUI
{
    internal sealed class ButtonScrollableFrame : ScrollableFrame
    {
        private const int c_btnHeight = 40;
        private int m_oldLen;
        private bool m_rendered;
        private readonly List<Button> m_buttons;
        private Button? m_affectedButton;
        private int m_buttonStart;
        private readonly Canvas m_canvas;

        internal override Size Size
        {
            get; set
            {
                if (value.Height < 80)
                {
                    value.Height = 80;
                }

                field = value;
            }
        }

        internal override Color ObjectColor
        {
            get;
            set
            {
                for (int i = 0; i < m_buttons.Count; i++)
                {
                    m_buttons[i].ObjectColor = value;
                }

                field = value;
            }
        }

        internal override Point Location { get; set; }

        internal Color BackgroundColor { get; set; }

        internal override bool IsRendered => m_rendered;

        internal Font Font
        {
            get;
            set
            {
                for (int i = 0; i < m_buttons.Count; i++)
                {
                    m_buttons[i].Font = value;
                    field = value;
                }
            }
        }

        internal int FontSize
        {
            get; set
            {
                for (int i = 0; i < m_buttons.Count; i++)
                {
                    m_buttons[i].FontSize = value;
                    field = value;
                }
            }
        }

        internal bool IsFocused
        {
            get
            {
                int mx = MouseManager.X;
                int my = MouseManager.Y;
                int x = Location.X;
                int y = Location.Y;
                return mx > x && mx < x + Size.Width && my > y && my < y + Size.Height;
            }
        }

        internal ButtonScrollableFrame(Canvas canvas)
        {
            m_canvas = canvas;
            m_buttons = [];
            Font = PCScreenFont.DefaultFont;
            FontSize = 16;
        }

        internal override void Clear()
        {
            m_canvas.DrawFilledRectangle(BackgroundColor, Location.X, Location.Y, Size.Width, Size.Height);
        }

        internal void AddButton(string text)
        {
            Color color = ObjectColor;
            int btnLen = m_buttons.Count;
            int w = Size.Width;
            int x = Location.X;
            int y = Location.Y + (btnLen * c_btnHeight);
            m_buttons.Add(new Button(m_canvas)
            {
                ObjectColor = color,
                BackgroundColor = color,
                Text = text,
                Size = new(w, c_btnHeight),
                Location = new(x, y),
                Font = Font,
                FontSize = FontSize
            });
        }

        internal void AddButtonClick(int index, EventHandler ev)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index, nameof(index));
            if (index < m_buttons.Count)
            {
                m_buttons[index].Click += ev;
            }
        }

        internal void ResetButtonClick(int index)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index, nameof(index));
            if (index < m_buttons.Count)
            {
                m_buttons[index].ClearClickEvent();
            }
        }

        internal void SetButtonText(int index, string text)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index, nameof(index));
            if (index < m_buttons.Count)
            {
                m_buttons[index].Text = text;
            }
        }

        internal override void Render()
        {
            m_canvas.DrawFilledRectangle(ObjectColor, Location.X, Location.Y, Size.Width, Size.Height);

            for (int i = m_buttonStart; i < m_buttons.Count; i++)
            {
                m_buttons[i].Render();
            }

            m_rendered = true;
        }

        internal override void Scroll(int delta)
        {
            if (delta == 0)
            {
                return;
            }

            int lastIndex = m_buttonStart;
            int pixels = Constants.ConvertToPPU(delta, out bool downScroll);
            (int q, int r) = Math.DivRem(pixels, c_btnHeight);

            if (downScroll)
            {
                m_buttonStart += q;
            }
            else
            {
                m_buttonStart -= q;
            }

            if (m_buttonStart < 0)
            {
                m_buttonStart = 0;
            }

            if (m_buttons.Count != 0 && m_buttonStart >= m_buttons.Count)
            {
                m_buttonStart = m_buttons.Count - 1;
            }

            if (lastIndex < m_buttonStart)
            {
                m_affectedButton?.ResetClip();
            }

            if (m_buttons.Count != 0)
            {
                m_affectedButton = m_buttons[m_buttonStart];
            }

            if (r != 0)
            {
                if (downScroll)
                {
                    m_affectedButton?.ClipDown(r);
                }
                else
                {
                    m_affectedButton?.ClipUp(r);
                }
            }
        }
    }
}
