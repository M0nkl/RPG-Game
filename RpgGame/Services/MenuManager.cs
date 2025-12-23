using System;
using RpgGame.Interfaces;

namespace RpgGame.Services
{
    public class MenuManager
    {
        private readonly IInput _input;
        private readonly IOutput _output;

        public MenuManager(IInput input, IOutput output)
        {
            _input = input;
            _output = output;
        }

        public int ShowMainMenu()
        {
            _output.WriteLine("=== Главное меню ===");
            _output.WriteLine("1) Новая игра");
            _output.WriteLine("2) Загрузить игру");
            _output.WriteLine("3) Выход");
            _output.Write("Выберите пункт: ");
            var key = _input.ReadKey(true);
            _output.WriteLine(string.Empty);
            return KeyToMenuChoice(key);
        }

        private int KeyToMenuChoice(ConsoleKeyInfo key)
        {
            return key.Key switch
            {
                ConsoleKey.D1 or ConsoleKey.NumPad1 => 1,
                ConsoleKey.D2 or ConsoleKey.NumPad2 => 2,
                ConsoleKey.D3 or ConsoleKey.NumPad3 => 3,
                _ => 0
            };
        }

        public int ShowInGameMenu()
        {
            _output.WriteLine("=== Меню игры ===");
            _output.WriteLine("1) Сражение");
            _output.WriteLine("2) Инвентарь");
            _output.WriteLine("3) Сохранить игру");
            _output.WriteLine("4) Выход в главное меню");
            _output.WriteLine("5) Статы персонажа");
            _output.Write("Ваш выбор: ");

            var key = _input.ReadKey(true);

            return key.Key switch
            {
                ConsoleKey.D1 => 1,
                ConsoleKey.D2 => 2,
                ConsoleKey.D3 => 3,
                ConsoleKey.D4 => 4,
                ConsoleKey.D5 => 5,
                _ => 0
            };
        }
    }
}
