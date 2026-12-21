using Cosmos.Executable.ELF;
using Cosmos.Kernel.System;
using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Cosmos.Kernel.System.Timers;
using SGOS_G3.GUI;
using SGOS_G3.GUI.Canvases;
using SGOS_G3.GUI.Internal;
using SGOS_G3.Resources;
using SGOS_G3.Setup;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Sys = Cosmos.Kernel.System;

namespace SGOS_G3
{
    /// <summary>
    /// Main kernel class - inherits from Cosmos.Kernel.System.Kernel.
    /// </summary>
    internal partial class Kernel : Sys.Kernel
    {
        protected override void BeforeRun()
        {
            DOSCanvas canvas = new(Canvas.GetFullScreen()) { Background = ConsoleColor.Black };
            TimerManager.Wait(850);

            Console.Clear();
            if (KeyboardManager.TryReadKey(out var ev))
            {
                canvas.Draw(Console.WindowWidth - 20, Console.WindowHeight, $"MOD: {ev.Modifiers} | {ev.Key}");
                TimerManager.Wait(100);

                if (KeyboardManager.ControlPressed && ev.Key == Key.D2)
                {
                    RecoveryCanvas rcv = new();
                    rcv.Render();
                }
            }

            WindowManager.Initialize();
        }

        protected override void Run()
        {
            KernelLoadCanvas kcanvas = new(Canvas.GetFullScreen());
            kcanvas.Render();

            if (!Directory.Exists("/0/"))
            {
                try
                {
                    ModernSetup modern = new(Canvas.GetFullScreen());
                    modern.Execute();
                }
                catch (Exception ex)
                {
                    Errors.ThrowConsoleBsod(ex);
                }
            }

            KernelGraphics kg = new();

            Window w = new();
            w.SetPosition(40, 40);
            w.SetSize(120, 40);
            w.Visible = true;

            StatusCode result = kg.StartLoop();

            if (result == StatusCode.ResourceNotFound)
            {
                Console.BackgroundColor = ConsoleColor.Black;
                Console.WriteLine("[ERROR] A required resource was not found.");
                Power.Halt();
            }

            // The kernel should only be run once since the loop is handled already.
            TimerManager.Wait(3000);
            Power.Shutdown();
        }

        private int RunTestSuite()
        {
            try
            {
                KernelNativeBridge bridge = new();
                ElfReader exec = ElfReader.Open(new MemoryStream(CustomFileResources.Elf_x64_X));
                exec.LoadImage();
                exec.Execute();
            }
            catch (Exception ex)
            {
                Errors.ThrowConsoleBsod(ex);
                return 0xCC;
            }

            return 0;
        }
    }
}
