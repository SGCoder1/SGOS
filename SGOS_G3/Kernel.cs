using Cosmos.Executable.ELF;
using Cosmos.Kernel.HAL.Devices.Storage;
using Cosmos.Kernel.System;
using Cosmos.Kernel.System.Diagnostics;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.FileSystem.Iso9660;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Input;
using Cosmos.Kernel.System.Storage;
using Cosmos.Kernel.System.Timers;
using SGOS_G3.GUI;
using SGOS_G3.GUI.Canvases;
using SGOS_G3.GUI.Internal;
using SGOS_G3.Resources;
using SGOS_G3.Setup;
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

            // Load da CD or the OS dies

            IBlockDevice? cdrom = StorageManager.GetDevice(StorageManager.DeviceCount - 1);
            Log.WriteString("Getting CD-ROM");
            if (cdrom is null)
            {
                throw new InvalidOperationException("CD-ROM device not found.");
            }

            if (!VfsManager.RegisterFileSystem("btcd", new Iso9660FileSystemType(cdrom)))
            {
                BeepError(2);
                return;
            }

            if (!VfsManager.TryMount("btcd", "", MountFlags.ReadOnly, "/cdrm", out _))
            {
                BeepError(3);
                return;
            }
        }

        protected override void Run()
        {
            KernelGraphics kg = new();

            try
            {
                kg.Override(new ScreenStartup(), false);        
                kg.StartLoop();

                while (kg.IsOverriden)
                {
                    TimerManager.Wait(100);
                }
            }
            catch (TypeInitializationException ex)
            {
                Errors.ThrowConsoleBsod(ex);
            }
            catch (Exception ex)
            {
                Errors.ThrowConsoleBsod(ex);
            }

            if (!Directory.Exists("/0/"))
            {
                try
                {
                    TimerManager.Wait(400); // because yes

                    kg.Override(new ModernSetup(), true);
                    while (kg.State == KernelState.Running)
                    {
                        TimerManager.Wait(100);
                    }
                }
                catch (Exception ex)
                {
                    Errors.ThrowConsoleBsod(ex);
                }
            }


            Window w = new();
            w.SetPosition(40, 40);
            w.SetSize(120, 40);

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
                ElfReader exec = ElfReader.Open(File.OpenRead("/cdrm/assets/elf/x64.elf"));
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

        private void BeepError(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.Beep(40, 200);
                TimerManager.Wait(500);
            }

            this.Stop();
        }
    }
}
