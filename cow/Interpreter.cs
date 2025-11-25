using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CowInterpreter
{
    public class Interpreter
    {
        private List<int> memory = new List<int> { 0 };
        private int pointer = 0;
        private int? register = null;
        private int instructionPointer = 0;
        private List<string> instructions = new List<string>();
        private Stack<int> loopStack = new Stack<int>();
        
        public string Output { get; private set; } = "";
        public Queue<int> InputQueue { get; set; } = new Queue<int>();

        public void Execute(string code)
        {
            ParseInstructions(code);
            
            while (instructionPointer < instructions.Count)
            {
                ExecuteInstruction(instructions[instructionPointer]);
                instructionPointer++;
            }
        }

        private void ParseInstructions(string code)
        {
            var tokens = code.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            instructions = tokens.Where(t => IsValidInstruction(t)).ToList();
        }

        private bool IsValidInstruction(string token)
        {
            var valid = new[] { "MoO", "MOo", "moO", "mOo", "moo", "MOO", "OOM", "oom", "mOO", "Moo", "OOO", "MMM" };
            return valid.Contains(token);
        }

        private void ExecuteInstruction(string instruction)
        {
            switch (instruction)
            {
                case "MoO": 
                    memory[pointer]++;
                    break;
                    
                case "MOo": 
                    memory[pointer]--;
                    break;
                    
                case "moO": 
                    pointer++;
                    if (pointer >= memory.Count)
                        memory.Add(0);
                    break;
                    
                case "mOo": 
                    pointer--;
                    if (pointer < 0)
                        pointer = 0;
                    break;
                    
                case "moo": 
                    if (memory[pointer] == 0)
                    {
                        int depth = 1;
                        instructionPointer++;
                        while (depth > 0 && instructionPointer < instructions.Count)
                        {
                            if (instructions[instructionPointer] == "moo") depth++;
                            if (instructions[instructionPointer] == "MOO") depth--;
                            instructionPointer++;
                        }
                        instructionPointer--;
                    }
                    else
                    {
                        loopStack.Push(instructionPointer);
                    }
                    break;
                    
                case "MOO": 
                    if (memory[pointer] != 0)
                    {
                        instructionPointer = loopStack.Peek();
                    }
                    else
                    {
                        if (loopStack.Count > 0)
                            loopStack.Pop();
                    }
                    break;
                    
                case "OOM": 
                    Output += (char)memory[pointer];
                    break;
                    
                case "oom": 
                    if (InputQueue.Count > 0)
                        memory[pointer] = InputQueue.Dequeue();
                    else
                        memory[pointer] = 0;
                    break;
                    
                case "mOO": 
                    if (memory[pointer] >= 0 && memory[pointer] < instructions.Count)
                    {
                        int savedIP = instructionPointer;
                        instructionPointer = memory[pointer];
                        ExecuteInstruction(instructions[instructionPointer]);
                        instructionPointer = savedIP;
                    }
                    break;
                    
                case "Moo": 
                    if (memory[pointer] == 0)
                    {
                        if (InputQueue.Count > 0)
                            memory[pointer] = InputQueue.Dequeue();
                        else
                            memory[pointer] = 0;
                    }
                    else
                    {
                        Output += (char)memory[pointer];
                    }
                    break;
                    
                case "OOO": 
                    memory[pointer] = 0;
                    break;
                    
                case "MMM": 
                    if (register == null)
                    {
                        register = memory[pointer];
                    }
                    else
                    {
                        memory[pointer] = register.Value;
                        register = null;
                    }
                    break;
            }
        }

        public int GetMemoryValue(int index)
        {
            return index >= 0 && index < memory.Count ? memory[index] : 0;
        }

        public int GetPointer()
        {
            return pointer;
        }
    }
}