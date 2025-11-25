using System;
using System.Collections.Generic;
using Xunit;

namespace CowInterpreter.Tests
{
    public class InterpreterTests
    {
        [Fact]
        public void TestMoO_IncrementsCell()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("MoO MoO MoO");
            Assert.Equal(3, interpreter.GetMemoryValue(0));
        }

        [Fact]
        public void TestMOo_DecrementsCell()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("MoO MoO MoO MOo");
            Assert.Equal(2, interpreter.GetMemoryValue(0));
        }

        [Fact]
        public void TestMoO_NextCell()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("MoO MoO moO MoO MoO MoO");
            Assert.Equal(2, interpreter.GetMemoryValue(0));
            Assert.Equal(3, interpreter.GetMemoryValue(1));
        }

        [Fact]
        public void TestmOo_PreviousCell()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("moO MoO MoO mOo MoO");
            Assert.Equal(1, interpreter.GetMemoryValue(0));
            Assert.Equal(2, interpreter.GetMemoryValue(1));
        }

        [Fact]
        public void TestOOO_SetsToZero()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("MoO MoO MoO OOO");
            Assert.Equal(0, interpreter.GetMemoryValue(0));
        }

        [Fact]
        public void TestOOM_OutputsCharacter()
        {
            var interpreter = new Interpreter();
            // ASCII 'A' = 65
            for (int i = 0; i < 65; i++)
            {
                interpreter.Execute("MoO");
            }
            interpreter.Execute("OOM");
            Assert.Equal("A", interpreter.Output);
        }

        [Fact]
        public void TestLoop_ExecutesWhileNonZero()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("MoO MoO MoO moo MOo moO MoO mOo MOO");
            Assert.Equal(0, interpreter.GetMemoryValue(0));
            Assert.Equal(3, interpreter.GetMemoryValue(1));
        }

        [Fact]
        public void TestLoop_SkipsWhenZero()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("moo MoO MoO MoO MOO");
            Assert.Equal(0, interpreter.GetMemoryValue(0));
        }

        [Fact]
        public void TestMoo_InputWhenZero()
        {
            var interpreter = new Interpreter();
            interpreter.InputQueue.Enqueue(42);
            interpreter.Execute("Moo");
            Assert.Equal(42, interpreter.GetMemoryValue(0));
        }

        [Fact]
        public void TestMoo_OutputWhenNonZero()
        {
            var interpreter = new Interpreter();
            // Set to 'H' (72)
            for (int i = 0; i < 72; i++)
            {
                interpreter.Execute("MoO");
            }
            interpreter.Execute("Moo");
            Assert.Equal("H", interpreter.Output);
        }

        [Fact]
        public void Testoom_ReadsInput()
        {
            var interpreter = new Interpreter();
            interpreter.InputQueue.Enqueue(99);
            interpreter.Execute("oom");
            Assert.Equal(99, interpreter.GetMemoryValue(0));
        }

        [Fact]
        public void TestMMM_CopyToRegister()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("MoO MoO MoO MMM");
            Assert.Equal(3, interpreter.GetMemoryValue(0));
        }

        [Fact]
        public void TestMMM_CopyFromRegister()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("MoO MoO MoO MMM moO MMM");
            Assert.Equal(3, interpreter.GetMemoryValue(0));
            Assert.Equal(3, interpreter.GetMemoryValue(1));
        }

        [Fact]
        public void TestHelloWorld()
        {
            var interpreter = new Interpreter();
            string helloCode = @"
                MoO MoO MoO MoO MoO MoO MoO MoO MoO MoO MOO moO MoO moO MoO MoO moO MoO MoO MoO 
                moO MoO MoO MoO MoO moO MoO MoO MoO MoO MoO moO MoO MoO MoO MoO MoO MoO moO MoO 
                MoO MoO MoO MoO MoO MoO moO MoO MoO MoO MoO MoO MoO MoO MoO moO MoO MoO MoO MoO 
                MoO MoO MoO MoO MoO moO MoO MoO MoO MoO MoO MoO MoO MoO MoO MoO moO MoO MoO MoO 
                MoO MoO MoO MoO MoO MoO MoO MoO moO MoO MoO MoO MoO MoO MoO MoO MoO MoO MoO MoO 
                MoO moO MoO MoO MoO MoO MoO MoO MoO MoO MoO MoO MoO MoO MoO mOo mOo mOo mOo mOo
                mOo mOo mOo mOo mOo mOo mOo mOo MOo moo moO moO moO moO moO moO moO moO MOo MOo 
                MOo MOo MOo MOo MOo MOo Moo moO moO moO MOo MOo MOo MOo MOo MOo MOo MOo MOo Moo 
                MoO MoO MoO MoO MoO MoO MoO Moo Moo moO MOo MOo MOo MOo MOo MOo MOo MOo MOo Moo 
                mOo mOo mOo mOo mOo mOo mOo MOo MOo MOo MOo MOo MOo Moo mOo MOo MOo MOo MOo MOo 
                MOo MOo MOo Moo moO moO moO moO moO MOo MOo MOo Moo moO moO moO Moo MoO MoO MoO 
                Moo mOo Moo MOo MOo MOo MOo MOo MOo MOo MOo Moo mOo mOo mOo mOo mOo mOo mOo MoO 
                Moo";
            
            interpreter.Execute(helloCode);
            Assert.Equal("Hello, world!", interpreter.Output);
        }

        [Fact]
        public void TestNestedLoops()
        {
            var interpreter = new Interpreter();
            interpreter.Execute("MoO MoO moo moO MoO MoO MoO moo MOo mOo MOO MOo mOo MOO");
            Assert.Equal(0, interpreter.GetMemoryValue(0));
            Assert.Equal(6, interpreter.GetMemoryValue(1));
        }
    }
}