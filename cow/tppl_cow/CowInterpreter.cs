using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace CowInterpreter
{
    public class CowInterpreter
    {
        private readonly int[] memory = new int[30000];
        private int currentCell = 0;

        private readonly List<string> instructions = new();
        private int instructionPointer = 0;

        private readonly TextWriter output;
        private readonly TextReader input;

        private int? register = null;

        private Dictionary<int, int> loopMap = new();

        public CowInterpreter(TextWriter? output = null, TextReader? input = null)
        {
            this.output = output ?? Console.Out;
            this.input = input ?? Console.In;
        }

        public void LoadProgram(string code)
        {
            var pattern = @"(moo|moO|mOo|mOO|Moo|MOo|MoO|MOO|OOO|MMM|OOM|oom)";
            var matches = Regex.Matches(code, pattern);

            instructions.Clear();
            loopMap.Clear();

            foreach (Match m in matches)
                instructions.Add(m.Value);

            BuildLoopMap();
        }

        private void BuildLoopMap()
        {
            Stack<int> stack = new();

            for (int i = 0; i < instructions.Count; i++)
            {
                if (instructions[i] == "moo")
                {
                    stack.Push(i);
                }
                else if (instructions[i] == "MOO")
                {
                    if (stack.Count == 0)
                    {
                        throw new InvalidOperationException(
                            $"Unmatched MOO (loop end) at instruction #{i}. " +
                            $"No matching moo (loop start) found before it.");
                    }

                    int start = stack.Pop();
                    loopMap[start] = i;
                    loopMap[i] = start;
                }
            }

            if (stack.Count > 0)
            {
                var unmatchedPositions = string.Join(", ", stack);
                throw new InvalidOperationException(
                    $"Unmatched moo (loop start) at position(s): {unmatchedPositions}. " +
                    $"Missing MOO (loop end) instruction(s).");
            }
        }

        public void Execute()
        {
            instructionPointer = 0;
            const int MAX_ITERATIONS = 50000000;
            int iterations = 0;

            while (instructionPointer < instructions.Count)
            {
                if (++iterations > MAX_ITERATIONS)
                {
                    throw new InvalidOperationException(
                        $"Execution timeout: Program exceeded {MAX_ITERATIONS} iterations. " +
                        $"Possible infinite loop detected.");
                }

                ExecuteInstruction(instructions[instructionPointer]);
                instructionPointer++;
            }
        }

        private void ExecuteInstruction(string inst)
        {
            switch (inst)
            {
                case "MoO": memory[currentCell]++; break;
                case "MOo": memory[currentCell]--; break;
                case "moO":
                    currentCell++;
                    if (currentCell >= memory.Length) currentCell = 0;
                    break;
                case "mOo":
                    currentCell--;
                    if (currentCell < 0) currentCell = memory.Length - 1;
                    break;

                case "moo":
                    if (memory[currentCell] == 0)
                        instructionPointer = loopMap[instructionPointer];
                    break;

                case "MOO":
                    if (memory[currentCell] != 0)
                        instructionPointer = loopMap[instructionPointer];
                    break;

                case "OOM":
                    output.Write(memory[currentCell]);
                    break;

                case "oom":
                    if (int.TryParse(input.ReadLine(), out int num))
                        memory[currentCell] = num;
                    break;

                case "Moo":
                    if (memory[currentCell] == 0)
                    {
                        int c = input.Read();
                        if (c >= 0) memory[currentCell] = c;
                    }
                    else output.Write((char)memory[currentCell]);
                    break;

                case "OOO":
                    memory[currentCell] = 0;
                    break;

                case "MMM":
                    if (register == null)
                        register = memory[currentCell];
                    else
                    {
                        memory[currentCell] = register.Value;
                        register = null;
                    }
                    break;

                case "mOO":
                    int idx = memory[currentCell];
                    if (idx >= 0 && idx < instructions.Count && instructions[idx] != "mOO")
                        ExecuteInstruction(instructions[idx]);
                    break;
            }
        }
    }
}