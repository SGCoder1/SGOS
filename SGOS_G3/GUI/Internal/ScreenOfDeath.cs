using Cosmos.Kernel.System;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using System.Drawing;

namespace SGOS_G3.GUI.Internal
{
    internal sealed class ScreenOfDeath : OverridingKernelGraphicObject
    {
        private _RenderState m_prvState;
        private _RenderState m_state;
        private Color m_background = Color.Blue;
        private Exception[] m_fualtingExceptionTree;
        private Exception m_faultingEx;
        private _FrameState m_frmState;
        private int m_currentExceptionPage;

        internal ScreenOfDeath(Exception ex)
        {
            m_faultingEx = ex;
            m_state = _RenderState.Initial;
            m_prvState = _RenderState.Initial;

            int count = 0;
            Exception? cx = m_faultingEx;
            while (cx != null)
            {
                count++;
                cx = cx.InnerException;
            }

            m_fualtingExceptionTree = new Exception[count];
            cx = m_faultingEx;
            for (int i = 0; i < count; i++)
            {
                m_fualtingExceptionTree[i] = cx!;
                cx = cx!.InnerException;
            }
        }

        internal override RenderTickResult RenderTick(Canvas canvas)
        {
            if (m_state == _RenderState.Initial)
            {
                canvas.Clear(m_background);
                m_state = _RenderState.MainExceptionPage;
                return RenderTickResult.Continue;
            }

            if (m_state != _RenderState.None && m_state != m_prvState)
            {
                canvas.Clear(m_background);
                m_prvState = m_state;
            }

            if (m_state == _RenderState.MainExceptionPage)
            {
                DOSCanvas dcv = new(canvas) { ShowImmediately = false, Background = ConsoleColor.Blue };
                dcv.Draw(2, 2, "The kernel ran into a fatal error and could not be handled.", true);
                dcv.Draw(2, 3, "Press any key to restart.", true);
                dcv.Draw(2, 4, $"CLR Exception Type: {m_faultingEx.GetType().Name}", true);
                dcv.Draw(2, 5, $"Crash Code: 0x{m_faultingEx.HResult:x8}", true);
                dcv.Draw(2, 6, "Message: " + m_faultingEx.Message, true);

                if (!Directory.Exists("/0/sys/"))
                {
                    dcv.Draw(2, Console.WindowWidth - 1, "[!] Unable to write crash dump.", true);
                }

                dcv.SetBind(0, ConsoleKey.Spacebar, "Restart");
                dcv.SetBind(1, ConsoleKey.S, "Stack Trace");
                dcv.SetBind(2, ConsoleKey.LeftArrow, "Previous");
                dcv.SetBind(3, ConsoleKey.RightArrow, "Next");
                dcv.WriteFooter();
                return RenderTickResult.Continue;
            }

            if (m_state == _RenderState.StackTracePage)
            {
                DOSCanvas dcv = new(canvas) { ShowImmediately = false, Background = ConsoleColor.Blue };
                dcv.DrawCentered(1, "Stack Trace");
                dcv.Draw(0, 3, m_fualtingExceptionTree[m_currentExceptionPage].StackTrace);
                
                dcv.SetBind(0, ConsoleKey.Spacebar, "Restart");
                dcv.SetBind(1, ConsoleKey.Escape, "Back");
                dcv.WriteFooter();
                return RenderTickResult.Continue;
            }

            return RenderTickResult.End;
        }

        internal override void OnKeyPress(KeyEvent key)
        {
            switch (m_state)
            {
                case _RenderState.MainExceptionPage:
                    {
                        switch (key.Key)
                        {
                            case Key.Spacebar:
                                Power.Reboot();
                                break;
                            case Key.S:
                                m_state = _RenderState.StackTracePage;
                                break;
                            case Key.LeftArrow:
                                BackExPage();
                                break;
                            case Key.RightArrow:
                                NextExPage();
                                break;
                        }

                        return;
                    }

                case _RenderState.StackTracePage:
                    {
                        switch (key.Key)
                        {
                            case Key.Spacebar:
                                Power.Reboot();
                                break;
                            case Key.Escape:
                                m_state = _RenderState.MainExceptionPage;
                                break;
                        }

                        return;
                    }
            }

            m_state = _RenderState.None;
        }

        private void NextExPage()
        {
            if (m_currentExceptionPage < m_fualtingExceptionTree.Length - 1)
            {
                m_currentExceptionPage++;
            }
        }

        private void BackExPage()
        {
            if (m_currentExceptionPage > 0)
            {
                m_currentExceptionPage--;
            }
        }

        private struct _FrameState
        {
            internal int exceptionPage;
        }

        private enum _RenderState
        {
            None,
            Initial,
            MainExceptionPage,
            StackTracePage,
        }
    }
}
