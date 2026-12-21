using System;

namespace SGOS_G3.Commands
{
    internal class Command
    {
        private readonly string _name;
        internal string Name => _name;


        internal Command(string name)
        {
            _name = name;
        }

        internal virtual void Execute(string[] args) { }

        private static void ReturnError(string s)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine(s);
            Console.ResetColor();
        }

        internal static void ReturnSyntaxError(string message)
        {
            ReturnError($"Syntax Error: {message}");
        }

        internal static void ReturnException(Exception exc)
        {
            Console.CursorVisible = false;
            Console.BackgroundColor = ConsoleColor.Cyan;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();
            Console.WriteLine("A fatal error occurred during execution: " + exc.Message);
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
