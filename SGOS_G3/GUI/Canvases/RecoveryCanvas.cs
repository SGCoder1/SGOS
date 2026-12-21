using Cosmos.Kernel.System;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Storage;

namespace SGOS_G3.GUI.Canvases
{
    internal sealed class RecoveryCanvas : ExtendedCanvas
    {
        internal override void Render()
        {
            const string RTitle = "SGOS Recovery Mode";
            const string RResetConf = "Are you sure you want to reset the OS?";

            DOSCanvas canvas = new(Canvas.GetFullScreen()) { Background = ConsoleColor.Black };
            OptionMenu menu = new(canvas) { UseSelectionBackground = true, Title = RTitle, TitleColor = ConsoleColor.Gray, Prompt = "Select what to do next." };

            menu.AddOption("Boot to OS");
            menu.AddOption("Boot in Safe Mode");
            menu.AddOption("Reset");
            menu.AddOption("Shut down");
            menu.AddOption("Restart");

            int eval = menu.EvaluateOption();
            switch (eval)
            {
                case 0: break;
                case 2:
                    {
                        OptionMenu dmenu = new(canvas) { UseSelectionBackground = true, Title = RTitle, TitleColor = ConsoleColor.Gray, Prompt = RResetConf };
                        dmenu.AddOption("Yes");
                        dmenu.AddOption("No");
                        eval = dmenu.EvaluateOption();

                        switch (eval)
                        {
                            case 0:
                                {
                                    if (VfsManager.TryGetMount("/0", out var mount))
                                    {
                                    }

                                    break;
                                }
                        }

                        break;
                    }
                case 3: Power.Shutdown(); break;
                case 4: Power.Reboot(); break;
            }

            canvas.Clear();
        }
    }
}
