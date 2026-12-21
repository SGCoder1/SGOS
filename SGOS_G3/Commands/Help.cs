using System;

namespace SGOS_G3.Commands
{
    internal class Help : Command
    {
        internal Help(string name) : base(name)
        {
        }

        internal override void Execute(string[] args)
        {
            if (false)
            {
                Console.WriteLine("Commands: 3");
                Console.WriteLine("-----------");
                Console.WriteLine("normalBoot - Reboots normally");
                Console.WriteLine("help - Shows this message");
                Console.WriteLine("reset - Resets the system");
                return;
            }

            Console.WriteLine("Commands: 5");
            Console.WriteLine("-----------\n");
            Console.WriteLine("CHDIR - Changes to the specified directory.");
            Console.WriteLine("FOLDER - Does folder operations");
            Console.WriteLine("HELP - Shows this message.");
            Console.WriteLine("LIST - Does folder operations");
            Console.WriteLine("RESET - Factory resets the system.");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("  WARNING: THIS WILL COMPLETELY ERASE ALL YOUR DATA.\n");
            Console.ResetColor();
        }
    }
}
