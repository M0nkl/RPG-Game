using RpgGame.Interfaces;
using System;

namespace RpgGame.Logger
{
    public class SimpleLogger
    {
        private readonly IOutput _output;

        public SimpleLogger(IOutput output)
        {
            _output = output;
        }

        public void Info(string message)
        {
            _output.WriteLine($"[INFO] {message}");
        }

        public void Warning(string message)
        {
            _output.WriteLine($"[WARN] {message}");
        }

        public void Error(string message)
        {
            _output.WriteLine($"[ERR] {message}");
        }
    }

    // Console adapter implementations
    public class ConsoleOutput : IOutput
    {
        public void WriteLine(string? text = null) => Console.WriteLine(text);
        public void Write(string? text) => Console.Write(text);
    }

    public class ConsoleInput : IInput
    {
        public string ReadLine() => Console.ReadLine() ?? string.Empty;
        public ConsoleKeyInfo ReadKey(bool intercept = false) => Console.ReadKey(intercept);
    }
}
