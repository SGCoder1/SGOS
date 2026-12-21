using System;
using System.IO;

namespace SGOS_G3.Commands
{
    internal class ChangeDirectory : Command
    {
        internal ChangeDirectory(string name) : base(name)
        {
        }

        internal override void Execute(string[] args)
        {
            if (args.Length == 1)
            {
                string folderName = args[0];
                try
                {
                    if (args[0] == "0:\\") Directory.SetCurrentDirectory("0:\\");
                    else Directory.SetCurrentDirectory($"0:\\{folderName}");
                }
                catch (Exception ex) { Console.WriteLine($"An error occured during execution: {ex.Message}"); }
            }
            else Console.WriteLine("Missing folder name");
        }
    }
}
