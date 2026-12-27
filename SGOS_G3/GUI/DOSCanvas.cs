using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace SGOS_G3.GUI
{
    internal sealed class DOSCanvas
    {
        private static readonly PCScreenFont s_console_font = PCScreenFont.DefaultFont;
        private readonly Canvas m_canvas;
        private Color m_background;
        private InlineArray4<ConsoleControlBind> m_binds;

        internal ConsoleColor Background
        {
            get;
            set
            {
                field = value;
                m_background = Convert(value);
                m_canvas.Clear(m_background);
            }
        }

        internal bool ShowImmediately { get; set; }

        internal DOSCanvas(Canvas canvas)
        {
            m_canvas = canvas;
            Console.CursorVisible = false;
        }

        internal void Clear() 
        { 
            m_canvas.Clear(m_background); 
            m_canvas.Display(); 
        }

        internal void ClearLines(int start, int length)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(start, nameof(start));
            ArgumentOutOfRangeException.ThrowIfNegative(length, nameof(length));
            
            int coord = start * s_console_font.Height;
            m_canvas.DrawFilledRectangle(m_background, 0, coord, Console.WindowWidth * s_console_font.Width, length * s_console_font.Height);
            
            if (ShowImmediately)
            {
                m_canvas.Display();
            }
        }

        internal void ClearBind(int index)
        {
            if (index == -1)
            {
                for (int i = 0; i < 4; i++)
                {
                    m_binds[i] = default;
                }

                return;
            }

            m_binds[index] = default;
        }

        internal void Draw(int left, int top) => Draw(left, top, 1);

        internal void Draw(int left, int top, int length)
        {
            int x = s_console_font.Width * left;
            int y = s_console_font.Height * top;
            m_canvas.DrawFilledRectangle(m_background, x, y, s_console_font.Width * length, s_console_font.Height);

            if (ShowImmediately)
            {
                m_canvas.Display();
            }
        }

        internal void Draw(int left, int top, string? value, bool indent = false)
        {
            value ??= "Text";

            int cfw = s_console_font.Width;
            int cfh = s_console_font.Height;

            int x = cfw * left;
            int y = cfh * top;

            if (indent)
            {
                int consoleWidth = m_canvas.Width / cfw;
                int charCount = consoleWidth - left;
                int pos = 0;
                
                while (pos < value.Length)
                {
                    if (value.Length - pos < charCount)
                    {
                        charCount = value.Length - pos;
                    }

                    m_canvas.DrawFilledRectangle(m_background, x, y, cfw * charCount, cfh);
                    m_canvas.DrawString(value.Substring(pos, charCount), s_console_font, Color.White, x, y);
                    pos += charCount;
                    y += cfh;
                }

                if (ShowImmediately)
                {
                    m_canvas.Display();
                }

                return;
            }


            m_canvas.DrawFilledRectangle(m_background, x, y, cfw * value.Length, cfh);
            m_canvas.DrawString(value, s_console_font, Color.White, x, y);
            
            if (ShowImmediately)
            {
                m_canvas.Display();
            }
        }

        internal void Draw(int left, int top, ConsoleColor foreground, string? text)
        {
            text ??= "Text";
            Console.BackgroundColor = Background;
            Console.ForegroundColor = foreground;
            Console.SetCursorPosition(left, top);
            Console.Write(text);
        }

        internal void DrawCentered(int top, string? value, bool indent = false)
        {
            value ??= "Text";
            int consoleWidth = m_canvas.Width / s_console_font.Width;
            int startX = (consoleWidth - value.Length) / 2;
            Draw(startX, top, value, indent);
        }

        internal void DrawOther(int left, int top, ConsoleColor background, int length)
        {
            int x = s_console_font.Width * left;
            int y = s_console_font.Height * top;

            Color otherBackground = Convert(background);
            m_canvas.DrawFilledRectangle(otherBackground, x, y, s_console_font.Width * length, s_console_font.Height);

            if (ShowImmediately)
            {
                m_canvas.Display();
            }
        }

        internal void DrawOther(int left, int top, ConsoleColor background, string? value)
        {
            int x = s_console_font.Width * left;
            int y = s_console_font.Height * top;
            value ??= "Text";

            Color otherBackground = Convert(background);
            m_canvas.DrawFilledRectangle(otherBackground, x, y, s_console_font.Width * value.Length, s_console_font.Height);
            m_canvas.DrawString(value, s_console_font, Color.White, x, y);
            
            if (ShowImmediately)
            {
                m_canvas.Display();
            }
        }

        internal void DrawOther(int left, int top, ConsoleColor background, ConsoleColor foreground, string? value)
        {
            int x = s_console_font.Width * left;
            int y = s_console_font.Height * top;
            value ??= "Text";

            Color otherBackground = Convert(background);
            m_canvas.DrawFilledRectangle(otherBackground, x, y, s_console_font.Width * value.Length, s_console_font.Height);
            m_canvas.DrawString(value, s_console_font, Convert(foreground), x, y);
            
            if (ShowImmediately)
            {
                m_canvas.Display();
            }
        }

        internal void WriteFooter()
        {
            int pos = 0;
            int wht = Console.WindowHeight - 1;

            ConsoleColor adaptedConColor = Background < ConsoleColor.Blue ? ConsoleColor.White : ConsoleColor.Gray;
            DrawOther(0, wht, adaptedConColor, Console.WindowWidth);

            for (int i = 0; i < 4; i++)
            {
                ConsoleControlBind bind = m_binds[i];
                if (EqualityComparer<ConsoleControlBind>.Default.Equals(bind, default)) 
                {
                    continue;
                }

                string key = GetKeyName(bind.key) ?? "$UNH";
                string optionToWrite = string.Concat(key, ": ", bind.description);
                int x = s_console_font.Width * pos;
                int y = s_console_font.Height * wht;

                if (i < 4 && !m_binds[i + 1].Equals(default(ConsoleControlBind)))
                {
                    optionToWrite += " | ";
                }

                pos += optionToWrite.Length;
                m_canvas.DrawString(optionToWrite, s_console_font, Color.Black, x, y);
            }

            if (ShowImmediately)
            {
                m_canvas.Display();
            }
        }

        internal void SetBind(int index, ConsoleKey key, string description)
        {
            if (description.Length > 12)
            {
                throw new StringTooLongException("Description cannot be longer than 12 characters long.", description);
            }

            ref ConsoleControlBind bind = ref m_binds[index];
            bind.key = key;
            bind.description = description;
        }

        private static string? GetKeyName(ConsoleKey key)
        {
            switch (key)
            {
                case ConsoleKey.Backspace: return "Bksp";
                case ConsoleKey.Tab: return "Tab";
                case ConsoleKey.Enter: return "Enter";
                case ConsoleKey.Escape: return "Esc";
                case ConsoleKey.Spacebar: return "Space";
                case ConsoleKey.LeftArrow: return "Left";
                case ConsoleKey.UpArrow: return "Up";
                case ConsoleKey.RightArrow: return "Right";
                case ConsoleKey.DownArrow: return "Down";
            }

            if (key > ConsoleKey.Help && key < ConsoleKey.A) // letters
            {
                int offset = key - ConsoleKey.D0;
                char c = (char)('0' + offset);
                return new string(c, 1);
            }

            if (key > ConsoleKey.D9 && key < ConsoleKey.LeftWindows) // letters
            {
                int offset = key - ConsoleKey.A;
                char c = (char)('A' + offset);
                return new string(c, 1);
            }

            return null;
        }

        private static Color Convert(ConsoleColor color) => color switch
        {
            ConsoleColor.Black => Color.Black,
            ConsoleColor.DarkBlue => Color.DarkBlue,
            ConsoleColor.DarkGreen => Color.DarkGreen,
            ConsoleColor.DarkCyan => Color.DarkCyan,
            ConsoleColor.DarkRed => Color.DarkRed,
            ConsoleColor.DarkMagenta => Color.DarkMagenta,
            ConsoleColor.DarkYellow => Color.OrangeRed,
            ConsoleColor.Gray => Color.Gray,
            ConsoleColor.DarkGray => Color.DarkGray,
            ConsoleColor.Blue => Color.Blue,
            ConsoleColor.Green => Color.Green,
            ConsoleColor.Cyan => Color.Cyan,
            ConsoleColor.Red => Color.Red,
            ConsoleColor.Magenta => Color.Magenta,
            ConsoleColor.Yellow => Color.Yellow,
            ConsoleColor.White => Color.White,
            _ => Color.Empty,
        };
    }

    internal struct ConsoleControlBind
    {
        internal ConsoleKey key;
        internal string description;
    }
}
