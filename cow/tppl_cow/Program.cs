using System;
using System.IO;

namespace CowInterpreter
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string filename = "hello.cow";

            if (!File.Exists(filename))
            {
                Console.WriteLine($"Error: File '{filename}' not found.");
                return;
            }

            try
            {
                string code = File.ReadAllText(filename);
                var interpreter = new CowInterpreter();
                interpreter.LoadProgram(code);
                interpreter.Execute();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
        }
    }
}