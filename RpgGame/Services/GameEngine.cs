using System;
using RpgGame.Interfaces;
using RpgGame.Logger;
using RpgGame.Services;
using RpgGame.Entities;
using RpgGame.Combat;
using RpgGame.Models;

namespace RpgGame.Services
{
    public class GameEngine
    {
        private readonly IInput _input;
        private readonly IOutput _output;
        private readonly SimpleLogger _logger;

        private readonly MenuManager _menu;
        private readonly CharacterCreationService _creation;
        private readonly SaveManager _saver;

        private Player? _player;
        private bool _running;

        public GameEngine(IInput input, IOutput output, SimpleLogger logger)
        {
            _input = input;
            _output = output;
            _logger = logger;

            _menu = new MenuManager(_input, _output);
            _creation = new CharacterCreationService(_input, _output);
            _saver = new SaveManager();
        }

        public void Run()
        {
            _running = true;

            while (_running)
            {
                var choice = _menu.ShowMainMenu();

                switch (choice)
                {
                    case 1:
                        StartNewGame();
                        InGameLoop();
                        break;

                    case 2:
                        LoadGameFlow();
                        if (_player != null)
                            InGameLoop();
                        break;

                    case 3:
                        _running = false;
                        break;

                    default:
                        _output.WriteLine("Некорректный выбор.");
                        break;
                }
            }
        }

        private void StartNewGame()
        {
            _player = _creation.CreateCharacter();
        }


        private void LoadGameFlow()
        {
            var slots = _saver.AvailableSlots();
            _output.WriteLine("Доступные слоты сохранений:");

            foreach (var s in slots)
                _output.WriteLine($"Слот {s}");

            _output.Write("Введите номер слота (1–5): ");
            var line = _input.ReadLine();

            if (!int.TryParse(line, out int chosenSlot) || chosenSlot < 1 || chosenSlot > 5)
            {
                _output.WriteLine("Неверный номер слота.");
                return;
            }

            var state = _saver.Load(chosenSlot);
            if (state == null)
            {
                _output.WriteLine("Ошибка загрузки. Файл отсутствует или повреждён.");
                return;
            }

            _player = new Player(state.Player.Name, state.Player.Class);
            SaveManager.ApplyPlayerState(_player, state.Player);

            _logger.Info($"Загружена игра. Персонаж: {_player.Name}, уровень {_player.Level}");
        }

        private void InGameLoop()
        {
            if (_player == null) return;

            bool playing = true;

            while (playing)
            {
                int choice = _menu.ShowInGameMenu();

                switch (choice)
                {
                    case 1:
                        StartBattle();
                        break;

                    case 2:
                        ShowInventory();
                        break;

                    case 3:
                        SaveGame();
                        break;

                    case 4:
                        playing = false;
                        break;

                    case 5:
                        ShowStats();
                        break;

                    default:
                        _output.WriteLine("Некорректный выбор.");
                        break;
                }
            }
        }

        private void StartBattle()
        {
            if (_player == null) return;

            var enemy = Enemy.GenerateRandom(_player.Level);
            var battle = new BattleSystem(_player, enemy, _input, _output);

            bool victory = battle.Start();

            if (victory)
            {
                int dropChance = RandomProvider.Instance.Next(100);

                if (dropChance < 30)
                {
                    var potion = new Inventory.Item
                    {
                        Id = Guid.NewGuid(),
                        Name = "Зелье лечения",
                        Type = Inventory.ItemType.Consumable,
                        HealAmount = 30
                    };

                    _player.Inventory.AddItem(potion);
                    _output.WriteLine($"Противник уронил предмет: {potion.Name}");
                }
            }

            _output.WriteLine("Нажмите любую клавишу...");
            _input.ReadKey(true);
        }

        private void ShowInventory()
        {
            if (_player == null) return;

            _output.WriteLine("=== Инвентарь ===");

            var items = _player.Inventory.Items;

            if (items.Count == 0)
            {
                _output.WriteLine("Инвентарь пуст.");
                _input.ReadKey(true);
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                _output.WriteLine($"{i + 1}) {it.Name} ({it.Type})");
            }

            _output.WriteLine("Нажмите Enter чтобы вернуться.");
            _input.ReadLine();
        }

        private void ShowStats()
        {
            if (_player == null) return;

            _output.WriteLine("=== Характеристики персонажа ===");
            _output.WriteLine($"Имя: {_player.Name}");
            _output.WriteLine($"Класс: {_player.Class}");
            _output.WriteLine($"Уровень: {_player.Level}");
            _output.WriteLine($"Опыт: {_player.Experience}");
            _output.WriteLine($"HP: {_player.CurrentHp}/{_player.MaxHp}");
            _output.WriteLine($"Атака: {_player.Attack}");
            _output.WriteLine($"Защита: {_player.Defense}");
            _output.WriteLine();

            if (_player.ActiveEffects.Count > 0)
            {
                _output.WriteLine("Активные эффекты:");
                foreach (var eff in _player.ActiveEffects)
                    _output.WriteLine($"- {eff.Name} ({eff.TurnsLeft} ходов)");
            }
            else
            {
                _output.WriteLine("Активных эффектов нет.");
            }

            _output.Write("Нажмите любую клавишу...");
            _input.ReadKey(true);
        }

        private void SaveGame()
        {
            if (_player == null) return;

            _output.Write("Введите номер слота (1–5): ");
            var line = _input.ReadLine();

            if (!int.TryParse(line, out int slot) || slot < 1 || slot > 5)
            {
                _output.WriteLine("Неверный слот.");
                return;
            }

            var state = new GameState
            {
                Player = SaveManager.PlayerToState(_player)
            };

            _saver.Save(state, slot);
            _output.WriteLine("Игра сохранена.");
        }
    }
}
