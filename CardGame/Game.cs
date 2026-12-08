using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CardGame
{
    // Хранит состояние партии и проверяет правила при каждом игровом действии
    public class Game
    {
        public const int CardsInStartingHand = 3;

        [JsonInclude]
        public List<Player> Players { get; private set; }

        [JsonInclude]
        public int CurrentIndex { get; private set; }

        [JsonInclude]
        public bool CardPlayed { get; private set; }

        [JsonInclude]
        public bool TurnHadAction { get; private set; }

        // Считает ходы подряд без розыгрыша карты и без атак
        [JsonInclude]
        public int IdleTurns { get; private set; }

        [JsonIgnore]
        public Player CurrentPlayer
        {
            get { return Players[CurrentIndex]; }
        }

        public Player Opponent
        {
            get { return Players[1 - CurrentIndex]; }
        }

        public Game(Player first, Player second)
        {
            if (first == null || second == null)
            {
                throw new ArgumentNullException(nameof(first), "Нужны два игрока.");
            }

            Players = new List<Player> { first, second };
            CurrentIndex = 0;
            CardPlayed = false;
            TurnHadAction = false;
            IdleTurns = 0;
        }

        // Восстанавливаем сохранённый ход и его флаги без повторной раздачи карт
        [JsonConstructor]
        public Game(List<Player> players, int currentIndex, bool cardPlayed,
            bool turnHadAction, int idleTurns)
        {
            if (players == null || players.Count != 2)
            {
                throw new ArgumentException("В партии должно быть ровно два игрока.", nameof(players));
            }

            Players = players;
            CurrentIndex = currentIndex;
            CardPlayed = cardPlayed;
            TurnHadAction = turnHadAction;
            IdleTurns = idleTurns;
        }

        // Раздаём стартовые руки, затем первый игрок берёт карту за начало хода
        public void Start()
        {
            if (Players.Count != 2)
            {
                throw new InvalidOperationException("Для партии нужно ровно два игрока.");
            }

            if (CurrentPlayer.Hand.Count > 0)
            {
                throw new InvalidOperationException("Партия уже начата.");
            }

            foreach (Player player in Players)
            {
                for (int i = 0; i < CardsInStartingHand; i++)
                {
                    player.DrawCard();
                }
            }

            BeginTurn();
        }

        public void PlayCard(int handIndex)
        {
            EnsureGameNotOver();

            if (CardPlayed)
            {
                throw new InvalidOperationException("В этом ходу карта уже разыграна.");
            }

            Player current = CurrentPlayer;
            if (handIndex < 0 || handIndex >= current.Hand.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(handIndex), "В руке нет карты с таким номером.");
            }

            // После проверок убираем карту из руки и применяем её эффекты
            ICard card = current.Hand[handIndex];
            current.Hand.RemoveAt(handIndex);
            card.Play(current, Opponent);

            CardPlayed = true;
            TurnHadAction = true;

            current.RemoveDeadCreatures();
            Opponent.RemoveDeadCreatures();
        }

        public void AttackCreature(int attackerIndex, int targetIndex)
        {
            EnsureGameNotOver();

            Creature attacker = GetReadyAttacker(attackerIndex);
            Player opponent = Opponent;

            if (targetIndex < 0 || targetIndex >= opponent.Board.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(targetIndex), "У противника нет существа с таким номером.");
            }

            Creature target = opponent.Board[targetIndex];
            if (!target.IsAlive())
            {
                throw new InvalidOperationException("Нельзя атаковать погибшее существо.");
            }

            // Оба существа наносят урон в этом бою, даже если одно из них погибнет
            int attackerDamage = attacker.Attack;
            int targetDamage = target.Attack;

            attacker.TakeDamage(targetDamage);
            target.TakeDamage(attackerDamage);
            attacker.MarkAttacked();

            CurrentPlayer.RemoveDeadCreatures();
            opponent.RemoveDeadCreatures();

            TurnHadAction = true;
        }

        public void AttackPlayer(int attackerIndex)
        {
            EnsureGameNotOver();

            Creature attacker = GetReadyAttacker(attackerIndex);
            Player opponent = Opponent;

            // Существа на столе защищают героя от прямой атаки существа
            if (opponent.Board.Count > 0)
            {
                throw new InvalidOperationException("Сначала нужно уничтожить всех существ противника.");
            }

            opponent.TakeDamage(attacker.Attack);
            attacker.MarkAttacked();
            TurnHadAction = true;
        }

        public void EndTurn()
        {
            EnsureGameNotOver();

            if (TurnHadAction)
            {
                IdleTurns = 0;
            }
            else
            {
                IdleTurns++;
            }

            CardPlayed = false;
            TurnHadAction = false;

            if (GetResult() != null)
            {
                return;
            }

            CurrentIndex = 1 - CurrentIndex;
            BeginTurn();
        }

        // Возвращаем имя победителя, «Ничья» или null, пока партия продолжается
        public string? GetResult()
        {
            bool firstDead = !Players[0].IsAlive();
            bool secondDead = !Players[1].IsAlive();

            if (firstDead && secondDead)
            {
                return "Ничья";
            }

            if (firstDead)
            {
                return Players[1].Name;
            }

            if (secondDead)
            {
                return Players[0].Name;
            }

            if (IdleTurns >= 2)
            {
                return "Ничья";
            }

            return null;
        }
        // Проверяем основные данные восстановленной партии перед продолжением игры
        public void Validate()
        {
            if (Players == null || Players.Count != 2)
            {
                throw new InvalidOperationException("В партии должно быть ровно два игрока.");
            }

            if (CurrentIndex < 0 || CurrentIndex > 1)
            {
                throw new InvalidOperationException("Некорректный номер текущего игрока.");
            }

            if (IdleTurns < 0)
            {
                throw new InvalidOperationException("Некорректный счётчик пропущенных ходов.");
            }

            foreach (Player player in Players)
            {
                if (player == null)
                {
                    throw new InvalidOperationException("Игрок отсутствует.");
                }

                if (player.MaxHealth <= 0 || player.Health < 0 || player.Health > player.MaxHealth)
                {
                    throw new InvalidOperationException("Некорректное здоровье игрока.");
                }

                if (player.Deck == null || player.Hand == null || player.Board == null)
                {
                    throw new InvalidOperationException("У игрока отсутствует часть игрового состояния.");
                }

                foreach (Creature creature in player.Board)
                {
                    if (creature == null || !creature.IsAlive())
                    {
                        throw new InvalidOperationException("На столе находится погибшее существо.");
                    }
                }
            }
        }

        // В начале хода обновляем атаки существ активного игрока и даём ему взять карту
        private void BeginTurn()
        {
            CurrentPlayer.ResetAttacks();

            if (CurrentPlayer.DrawCard())
            {
                TurnHadAction = true;
            }
        }

        private void EnsureGameNotOver()
        {
            if (GetResult() != null)
            {
                throw new InvalidOperationException("Партия уже завершена.");
            }
        }

        // Общая проверка атакующего для боя с существом и для атаки героя
        private Creature GetReadyAttacker(int index)
        {
            Player current = CurrentPlayer;

            if (index < 0 || index >= current.Board.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "На столе нет существа с таким номером.");
            }

            Creature attacker = current.Board[index];

            if (!attacker.IsAlive())
            {
                throw new InvalidOperationException("Погибшее существо не может атаковать.");
            }

            if (attacker.HasAttacked)
            {
                throw new InvalidOperationException("Это существо уже атаковало в этом ходу.");
            }

            return attacker;
        }
    }

}
