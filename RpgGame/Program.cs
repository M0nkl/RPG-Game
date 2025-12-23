using System;
using RpgGame.Services;
using RpgGame.Logger;
using RpgGame.Interfaces;

namespace RpgGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IOutput output = new ConsoleOutput();
            IInput input = new ConsoleInput();
            var logger = new SimpleLogger(output);

            var engine = new GameEngine(input, output, logger);
            engine.Run();
        }
    }
}
