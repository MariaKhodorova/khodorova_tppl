using System;
using System.IO;

namespace CowInterpreter
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: dotnet run <filename.cow>");
                return;
            }

            string filename = args[0];
            
            if (!File.Exists(filename))
            {
                Console.WriteLine($"Error: File '{filename}' not found.");
                return;
            }

            string code = File.ReadAllText(filename);
            
            var interpreter = new Interpreter();
            
            try
            {
                interpreter.Execute(code);
                Console.Write(interpreter.Output);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing program: {ex.Message}");
            }
        }
    }
}