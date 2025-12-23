using System;
using RpgGame.Entities;
using RpgGame.Interfaces;
using RpgGame.Inventory;

namespace RpgGame.Combat
{
    public class BattleSystem
    {
        private readonly Player _player;
        private readonly Enemy _enemy;

        private readonly IInput _input;
        private readonly IOutput _output;

        public BattleSystem(Player player, Enemy enemy, IInput input, IOutput output)
        {
            _player = player;
            _enemy = enemy;
            _input = input;
            _output = output;
        }

        public bool Start()
        {
            _output.WriteLine($"Бой начался: {_player.Name} против {_enemy.Name}");

            while (_player.IsAlive && _enemy.IsAlive)
            {
                RenderStatus();
                ShowActions();

                var key = _input.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.D1:
                        PlayerAttack();
                        break;
                    case ConsoleKey.D2:
                        PlayerDefend();
                        break;
                    case ConsoleKey.D3:
                        UseConsumable();
                        break;
                    case ConsoleKey.D4:
                        _output.WriteLine("Вы сбежали.");
                        return false;
                }

                _player.TickEffects(); // <---- Важное добавление

                if (_enemy.IsAlive)
                    EnemyTurn();
            }

            if (!_player.IsAlive)
            {
                _output.WriteLine("Вы погибли.");
                return false;
            }


            _output.WriteLine("Победа!");
            return true;
        }

        private void RenderStatus()
        {
            _output.WriteLine("----");
            _output.WriteLine($"{_player.Name}: {_player.CurrentHp}/{_player.MaxHp} HP");
            _output.WriteLine($"{_enemy.Name}: {_enemy.CurrentHp}/{_enemy.MaxHp} HP");
            _output.WriteLine("Активные эффекты:");

            if (_player.ActiveEffects.Count == 0)
                _output.WriteLine("- Нет");
            else
                foreach (var eff in _player.ActiveEffects)
                    _output.WriteLine($"- {eff.Name} ({eff.TurnsLeft} ходов)");

            _output.WriteLine("----");
        }

        private void ShowActions()
        {
            _output.WriteLine("1) Атака");
            _output.WriteLine("2) Защита");
            _output.WriteLine("3) Использовать предмет");
            _output.WriteLine("4) Бегство");
            _output.Write("Ваш выбор: ");
        }

        private void PlayerAttack()
        {
            int dmg = Math.Max(0, _player.Attack - _enemy.Defense);
            _enemy.CurrentHp -= dmg;

            _output.WriteLine($"Вы нанесли {_enemy.Name} {dmg} урона!");
        }

        private void PlayerDefend()
        {
            int dmg = Math.Max(0, _enemy.Attack - (_player.Defense + 3));
            _player.CurrentHp -= dmg;

            _output.WriteLine($"Вы защищаетесь. Получено {dmg} урона.");
        }

        private void UseConsumable()
        {
            var items = _player.Inventory.Items;

            int idx = 1;
            foreach (var item in items)
                _output.WriteLine($"{idx++}) {item.Name}");

            _output.Write("Введите номер предмета: ");
            if (!int.TryParse(_input.ReadLine(), out int choice)) return;

            if (choice < 1 || choice > items.Count) return;

            var selected = items[choice - 1];

            if (selected.HealAmount > 0)
            {
                _player.CurrentHp = Math.Min(_player.MaxHp, _player.CurrentHp + selected.HealAmount);
                _output.WriteLine($"Вы выпили {selected.Name}, восстановлено {selected.HealAmount} HP.");
            }
            else if (selected.Effect != null)
            {
                selected.Effect.Apply(_player);
                _player.ActiveEffects.Add(selected.Effect);
                _output.WriteLine($"Активирован эффект: {selected.Effect.Name}");
            }

            _player.Inventory.RemoveItem(selected.Id);
        }

        private void EnemyTurn()
        {
            int dmg = Math.Max(0, _enemy.Attack - _player.Defense);
            _player.CurrentHp -= dmg;

            _output.WriteLine($"{_enemy.Name} наносит вам {dmg} урона.");
            _input.ReadKey(true);
        }
    }
}
