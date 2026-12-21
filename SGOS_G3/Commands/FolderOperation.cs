using System;
using System.IO;

namespace SGOS_G3.Commands
{
    internal class FolderOperation : Command
    {
        internal FolderOperation(string name) : base(name)
        {
        }

        internal override void Execute(string[] args)
        {
            if (args.Length < 2) ReturnSyntaxError("Syntax Error: Missing option CREATE [name]");
            else if (args[1] == null || args[1] == "")
                ReturnSyntaxError("The file name cannot be an empty or null string.");
            else
            {
                try
                {
                    Directory.CreateDirectory(args[^1]);
                    Console.WriteLine("Folder created successfully: " + args[^1]);
                }
                catch (Exception e) { ReturnException(e); }
            }
        }
    }
}
