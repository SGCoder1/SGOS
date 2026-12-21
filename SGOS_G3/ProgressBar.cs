using SGOS_G3.GUI;

namespace SGOS_G3
{
    internal class ProgressBar
    {
        private bool m_baseDrawn;
        private readonly DOSCanvas m_canvas;
        private const int maxProgress = 50;
        private readonly int m_startLeft;
        private readonly int m_startTop;
        private readonly ConsoleColor m_temp;

        internal ProgressBar(DOSCanvas canvas, int left, int top)
        {
            m_startLeft = left;
            m_startTop = top;
            m_temp = Console.BackgroundColor;
            m_canvas = canvas;
        }

        internal void Update(int currentProgress)
        {
            if (!m_baseDrawn)
            {
                m_canvas.DrawOther(m_startLeft, m_startTop, ConsoleColor.Black, maxProgress);
                m_baseDrawn = true;
            }

            int cellsToColor = currentProgress / 2;
            m_canvas.DrawOther(m_startLeft, m_startTop, ConsoleColor.Green, cellsToColor);
        }

        internal void Destroy()
        {
            m_canvas.DrawOther(m_startLeft, m_startTop, m_temp, maxProgress);
            Console.BackgroundColor = m_temp;
        }
    }
}
