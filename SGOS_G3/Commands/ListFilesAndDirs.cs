using System;
using System.IO;

namespace SGOS_G3.Commands
{
    internal class ListFilesAndDirs : Command
    {
        internal ListFilesAndDirs(string name) : base(name) { }

        internal override void Execute(string[] args)
        {
            var rootList = Directory.GetFiles(Directory.GetCurrentDirectory());
            var rootDirList = Directory.GetDirectories(Directory.GetCurrentDirectory());
            foreach (var dir in rootDirList) Console.WriteLine($"{dir} : DIR");
            foreach (var file in rootList) Console.WriteLine(file);
        }
    }
}
