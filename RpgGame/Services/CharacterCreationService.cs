using System;
using RpgGame.Interfaces;
using RpgGame.Entities;

namespace RpgGame.Services
{
    public class CharacterCreationService
    {
        private readonly IInput _input;
        private readonly IOutput _output;

        public CharacterCreationService(IInput input, IOutput output)
        {
            _input = input;
            _output = output;
        }

        public Player CreateCharacter()
        {
            _output.Write("Введите имя персонажа: ");
            var name = _input.ReadLine().Trim();
            if (string.IsNullOrWhiteSpace(name)) name = "Hero";

            _output.WriteLine("Выберите класс:");
            _output.WriteLine("1) Warrior");
            _output.WriteLine("2) Mage");
            _output.WriteLine("3) Rogue");
            _output.Write("Ваш выбор: ");
            var key = _input.ReadKey(true);
            _output.WriteLine(string.Empty);

            string playerClass = key.Key switch
            {
                ConsoleKey.D2 or ConsoleKey.NumPad2 => "Mage",
                ConsoleKey.D3 or ConsoleKey.NumPad3 => "Rogue",
                _ => "Warrior"
            };

            var player = new Player(name, playerClass);
            return player;
        }
    }
}
