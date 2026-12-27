using Cosmos.Kernel.System;
using Cosmos.Kernel.System.Graphics;
using SGOS_G3.GUI;
using System.Diagnostics;

namespace SGOS_G3
{
    internal static class Errors
    {
        public static void ReturnException(Exception ex, string errCode)
        {
            Console.CursorVisible = false;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();
            Console.WriteLine($"[{errCode}]: An error occurred: " + ex.Message);
            Console.WriteLine(ex.InnerException?.Message);
            Console.ForegroundColor = ConsoleColor.White;
            for (int i = 0; i < 3000; i++) { i--; }
        }

        internal static void ThrowConsoleBsod(Exception ex)
        {
            DOSCanvas canvas = new(Canvas.GetFullScreen()) { Background = ConsoleColor.Blue };
            canvas.Draw(2, 2, "The kernel ran into a fatal error and could not be handled.");
            canvas.Draw(2, 3, "Press any key to restart.");
            canvas.Draw(2, 5, $"Message: {ex.Message}", true);
            canvas.Draw(2, 7, $"CLR Exception Type: {ex.GetType().Name}");
            canvas.Draw(2, 8, $"Crash Code: 0x{ex.HResult:x8}");
            canvas.Draw(0, 10, ex.StackTrace);

            StackTrace smallTrace = new(ex);
            StackFrame[] frames = smallTrace.GetFrames();

            for (int i = 0; i < frames.Length; i++)
            {
                if (i == 4)
                {
                    // Limit because of how the console works.
                    break;
                }

                canvas.Draw(2, 11 + i, frames[i].ToString());
            }

            Console.ReadKey(true);
            Power.Reboot();
        }

        internal static void ThrowConsoleBsod(TypeInitializationException ex)
        {
            DOSCanvas canvas = new(Canvas.GetFullScreen()) { Background = ConsoleColor.Blue };
            canvas.Draw(2, 2, "The kernel ran into a fatal error and could not be handled.");
            canvas.Draw(2, 3, "Press any key to restart.");
            canvas.Draw(2, 5, "Message: A type initialization error occured.");
            canvas.Draw(2, 6, $"Inner Message: {ex.InnerException?.Message}");
            canvas.Draw(2, 8, $"Crash Code: 0x{ex.HResult:x8}");

            if (!Directory.Exists("/0/sys/"))
            {
                canvas.Draw(2, 10, "[!] Unable to write crash dump.");
            }

            Console.ReadKey(true);
            Power.Reboot();
        }

    }
}
