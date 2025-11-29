using System;
using System.IO;
using Xunit;

namespace CowInterpreter.Tests
{
    public class CowInterpreterTests
    {
        private CowInterpreter CreateInterpreter(out StringWriter output, string input = "")
        {
            output = new StringWriter();
            var inputReader = new StringReader(input);
            return new CowInterpreter(output, inputReader);
        }

        #region Базовые инструкции - работают

        [Fact]
        public void MoO_Increment()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("MoO MoO MoO OOM");
            interpreter.Execute();
            Assert.Equal("3", output.ToString());
        }

        [Fact]
        public void MOo_Decrement()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("MoO MoO MoO MoO MoO MOo MOo OOM");
            interpreter.Execute();
            Assert.Equal("3", output.ToString());
        }

        [Fact]
        public void OOO_Zero()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("MoO MoO MoO MoO MoO OOO OOM");
            interpreter.Execute();
            Assert.Equal("0", output.ToString());
        }

        [Fact]
        public void MultipleOutputs()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("MoO OOM MoO OOM MoO OOM");
            interpreter.Execute();
            Assert.Equal("123", output.ToString());
        }

        #endregion

        #region Движение указателя - работают

        [Fact]
        public void moO_MoveRight()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("MoO MoO MoO moO MoO MoO MoO MoO MoO OOM");
            interpreter.Execute();
            Assert.Equal("5", output.ToString());
        }

        [Fact]
        public void mOo_MoveLeft()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("MoO MoO MoO MoO MoO MoO MoO moO mOo OOM");
            interpreter.Execute();
            Assert.Equal("7", output.ToString());
        }

        #endregion

        #region Регистр MMM - работает

        [Fact]
        public void MMM_SaveRestore()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("MoO MoO MoO MoO MoO MMM OOO MMM OOM");
            interpreter.Execute();
            Assert.Equal("5", output.ToString());
        }

        #endregion

        #region Циклы - работают

        [Fact]
        public void Loop_SkipWhenZero()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("moo MoO MoO MoO MOO OOM");
            interpreter.Execute();
            Assert.Equal("0", output.ToString());
        }

        #endregion

        #region Обработка ошибок - работают

        [Fact]
        public void UnmatchedMOO_Error()
        {
            var interpreter = CreateInterpreter(out var output);
            var ex = Assert.Throws<InvalidOperationException>(() =>
            {
                interpreter.LoadProgram("MoO MOO");
            });
            Assert.Contains("Unmatched MOO", ex.Message);
        }

        [Fact]
        public void UnmatchedMoo_Error()
        {
            var interpreter = CreateInterpreter(out var output);
            var ex = Assert.Throws<InvalidOperationException>(() =>
            {
                interpreter.LoadProgram("moo MoO");
            });
            Assert.Contains("Unmatched moo", ex.Message);
        }

        #endregion

        #region Простые случаи - работают

        [Fact]
        public void EmptyProgram()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("");
            interpreter.Execute();
            Assert.Equal("", output.ToString());
        }

        [Fact]
        public void IgnoreInvalidText()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("Hello MoO World MoO MoO OOM");
            interpreter.Execute();
            Assert.Equal("3", output.ToString());
        }

        [Fact]
        public void NegativeNumber()
        {
            var interpreter = CreateInterpreter(out var output);
            interpreter.LoadProgram("MOo OOM");
            interpreter.Execute();
            Assert.Equal("-1", output.ToString());
        }

        #endregion

        #region Символы (Moo) - работают

        [Fact]
        public void Moo_OutputChar_A()
        {
            var interpreter = CreateInterpreter(out var output);
            // 65 = 'A'
            string code = "";
            for (int i = 0; i < 65; i++) code += "MoO ";
            code += "Moo";

            interpreter.LoadProgram(code);
            interpreter.Execute();
            Assert.Equal("A", output.ToString());
        }

        [Fact]
        public void Moo_OutputChar_Hi()
        {
            var interpreter = CreateInterpreter(out var output);
            // H = 72, i = 105
            string code = "";
            for (int i = 0; i < 72; i++) code += "MoO ";
            code += "Moo moO ";
            for (int i = 0; i < 105; i++) code += "MoO ";
            code += "Moo";

            interpreter.LoadProgram(code);
            interpreter.Execute();
            Assert.Equal("Hi", output.ToString());
        }

        #endregion
    }
}