using System.ComponentModel;

namespace SGOS_G3.GUI
{
    internal sealed class OptionMenu
    {
        private readonly DOSCanvas m_canvas;
        private readonly List<string> m_options;

        internal string Prompt { get; set; } = string.Empty;

        internal bool IncludeFooter { get; set; }

        internal bool UseSelectionBackground { get; set; }

        internal int StartTop { get; set; }

        internal string Title { get; set; } = string.Empty;

        internal ConsoleColor TitleColor { get; set; } = ConsoleColor.Black;

        internal OptionMenu(DOSCanvas canvas)
        {
            m_canvas = canvas;
            m_options = [];
        }

        internal OptionMenu(DOSCanvas canvas, ReadOnlySpan<string> options)
        {
            m_canvas = canvas;
            m_options = [];

            if (options.Length >= 4)
            {
                m_options.AddRange(options.Slice(0, 4));
                return;
            }

            m_options.AddRange(options);
        }

        internal void AddOption(string option)
        {
            if (m_options.Count < 4)
            {
                m_options.Add(option);
            }
        }

        internal void ClearOptions() => m_options.Clear();

        internal int EvaluateOption()
        {
            if (m_options.Count == 0)
            {
                return -1;
            }

            int index = 0;
            int lastIndex = m_options.Count - 1;

            m_canvas.Clear();

            if (UseSelectionBackground && !string.IsNullOrEmpty(Title))
            {
                m_canvas.DrawOther(0, 0, TitleColor, Console.WindowWidth);
                m_canvas.DrawOther(0, 0, TitleColor, Title);
            }

            if (IncludeFooter)
            {
                m_canvas.WriteFooter();
            }

            ConsoleKeyInfo info = default;
            while (info.Key != ConsoleKey.Enter)
            {
                WritePrompt();

                if (UseSelectionBackground)
                {
                    m_canvas.ClearLines(4, m_options.Count);
                    for (int i = 0; i < m_options.Count; i++)
                    {
                        string option = m_options[i];
                        ConsoleColor back = i == index ? InvertColor(m_canvas.Background) : m_canvas.Background;
                        ConsoleColor fore = i == index ? m_canvas.Background : InvertColor(m_canvas.Background);

                        m_canvas.DrawOther(0, i + 4, back, Console.WindowWidth);
                        m_canvas.DrawOther(0, i + 4, back, fore, option);
                    }
                }
                else
                {
                    for (int i = 0; i < m_options.Count; i++)
                    {
                        string prefix = i == index ? "[>] " : "[ ] ";
                        string option = m_options[i];
                        m_canvas.Draw(10, i + 4, string.Concat(prefix, option));
                    }
                }

                info = Console.ReadKey(true);
                if (info.Key == ConsoleKey.UpArrow && index != 0)
                {
                    index--;
                }

                if (info.Key == ConsoleKey.DownArrow && index != lastIndex)
                {
                    index++;
                }
            }

            return index;
        }

        private void WritePrompt()
        {
            int consumed = 0;
            int start = UseSelectionBackground ? 0 : 10;
            int promptBaseTop = UseSelectionBackground ? string.IsNullOrEmpty(Title) ? 0 : 1 : 3;
            int promptLength = UseSelectionBackground ? 80 : 55;
            string prompt = Prompt;

            while (prompt.Length > promptLength)
            {
                m_canvas.Draw(start, promptBaseTop, prompt.Substring(consumed, promptLength));
                promptBaseTop++;
                consumed += promptLength;
            }

            m_canvas.Draw(start, promptBaseTop, prompt.Substring(consumed));
        }

        private ConsoleColor InvertColor(ConsoleColor color)
        {
            return color switch
            {
                ConsoleColor.Black => ConsoleColor.White,
                ConsoleColor.DarkBlue => ConsoleColor.Blue,
                ConsoleColor.DarkGreen => ConsoleColor.Green,
                ConsoleColor.DarkCyan => ConsoleColor.Cyan,
                ConsoleColor.DarkRed => ConsoleColor.Red,
                ConsoleColor.DarkMagenta => ConsoleColor.Magenta,
                ConsoleColor.DarkYellow => ConsoleColor.Yellow,
                ConsoleColor.Gray => ConsoleColor.DarkGray,
                ConsoleColor.DarkGray => ConsoleColor.Gray,
                ConsoleColor.Blue => ConsoleColor.DarkBlue,
                ConsoleColor.Green => ConsoleColor.DarkGreen,
                ConsoleColor.Cyan => ConsoleColor.DarkCyan,
                ConsoleColor.Red => ConsoleColor.DarkRed,
                ConsoleColor.Magenta => ConsoleColor.DarkMagenta,
                ConsoleColor.Yellow => ConsoleColor.DarkYellow,
                ConsoleColor.White => ConsoleColor.Black,
                _ => throw new InvalidEnumArgumentException("color", (int)color, typeof(ConsoleColor)),
            };
        }
    }
}
