namespace SGOS_G3.Commands
{
    internal class Manager
    {
        private readonly List<Command> cmds;

        internal Manager()
        {
            cmds = new()
            {
                new ChangeDirectory("chdir"),
                new FolderOperation("folder"),
                new Help("help"),
                new ListFilesAndDirs("list"),
                new Reset("reset"),
            };

        }

        internal string Process(string input)
        {
            var arr = input.Split();
            var cmdName = arr[0];
            List<string> args = new();

            // Adds each CLI argument to process and execute.
            int ctr = 0;
            foreach (string s in arr)
            {
                if (ctr != 0) { args.Add(s); }
                ++ctr;
            }

            // Execution starts here.
            foreach (Command cmd in cmds)
            {
                if (cmd.Name == cmdName.ToLowerInvariant()) { cmd.Execute(args.ToArray()); }
            }
            return $"The command you typed ({cmdName}) does not exist.";
        }

    }
}
