using Microsoft.VisualStudio.TestTools.UnitTesting;
using TacticalGame.Core.Board;
using TacticalGame.Core.Game;
using TacticalGame.Core.Serialization;
using TacticalGame.Core.Units;
using TacticalGame.AI;

namespace TacticalGame.Tests
{
    [TestClass]
    public class CoreTests
    {
        [TestMethod]
        public void Warrior_CalculateDamage_ReturnsBaseDamage()
        {
            var warrior = new Warrior();
            var target = new Archer();
            Assert.AreEqual(25, warrior.CalculateDamage(target));
        }

        [TestMethod]
        public void Mage_CalculateDamage_BonusOnLowHealth()
        {
            var mage = new Mage();
            var target = new Warrior();
            target.CurrentHealth = 50; // меньше половины MaxHealth (120)
            Assert.AreEqual(30, mage.CalculateDamage(target));
        }

        [TestMethod]
        public void GameBoard_CanAttack_ManhattanDistance()
        {
            var board = new GameBoard();
            var warrior = new Warrior { X = 2, Y = 2 };
            var target = new Archer { X = 2, Y = 3 };
            Assert.IsTrue(board.CanAttack(warrior, target)); // расстояние 1 <= AttackRange 1

            target.X = 2; target.Y = 5; // расстояние 3 > 1
            Assert.IsFalse(board.CanAttack(warrior, target));
        }

        [TestMethod]
        public void ActionResolver_GetAvailableMoves_RespectsMoveRangeAndOccupiedCells()
        {
            var state = new GameState();
            state.InitializeNewGame(Difficulty.Normal);
            var resolver = new ActionResolver(state);

            var warrior = state.PlayerUnits[0]; // (2, 7)
            var moves = resolver.GetAvailableMoves(warrior);

            // (2, 5) достижима за 2 шага
            CollectionAssert.Contains(moves, (2, 5));
            // (4, 7) занята Лучником — недостижима
            CollectionAssert.DoesNotContain(moves, (4, 7));
            // (2, 4) за 3 шага — недостижима
            CollectionAssert.DoesNotContain(moves, (2, 4));
        }

        [TestMethod]
        public void ActionResolver_TryMoveUnit_SetsHasMovedFlag()
        {
            var state = new GameState();
            state.InitializeNewGame(Difficulty.Normal);
            var resolver = new ActionResolver(state);

            var warrior = state.PlayerUnits[0];
            bool moved = resolver.TryMoveUnit(warrior, 2, 5);

            Assert.IsTrue(moved);
            Assert.IsTrue(warrior.HasMoved);
            Assert.AreEqual(2, warrior.X);
            Assert.AreEqual(5, warrior.Y);
        }

        [TestMethod]
        public void ActionResolver_TryAttackUnit_MageAreaAttackHitsMultipleTargets()
        {
            var state = new GameState();
            state.InitializeNewGame(Difficulty.Normal);
            var resolver = new ActionResolver(state);

            // Ставим врагов рядом
            var enemy1 = state.EnemyUnits[0];
            var enemy2 = state.EnemyUnits[1];
            state.Board.RemoveUnit(enemy1);
            state.Board.RemoveUnit(enemy2);
            state.Board.PlaceUnit(enemy1, 3, 3);
            state.Board.PlaceUnit(enemy2, 4, 3);

            var mage = new Mage { X = 3, Y = 2 };
            state.PlayerUnits.Add(mage);
            state.Board.PlaceUnit(mage, 3, 2);

            int hpBefore1 = enemy1.CurrentHealth;
            int hpBefore2 = enemy2.CurrentHealth;

            resolver.TryAttackUnit(mage, enemy1);

            Assert.IsTrue(enemy1.CurrentHealth < hpBefore1);
            Assert.IsTrue(enemy2.CurrentHealth < hpBefore2); // AoE задел второго
        }

        [TestMethod]
        public void GameSerializer_SerializeAndDeserialize_RestoresState()
        {
            var state = new GameState();
            state.InitializeNewGame(Difficulty.Normal);
            state.EnemyUnits[0].CurrentHealth = 95;
            state.CurrentRound = 3;
            state.IsPlayerTurn = false;

            var save = state.CreateSaveData();
            string json = GameSerializer.Serialize(save);
            var loaded = GameSerializer.Deserialize(json);

            Assert.IsNotNull(loaded);
            Assert.AreEqual(3, loaded.CurrentRound);
            Assert.IsFalse(loaded.IsPlayerTurn);
            Assert.AreEqual(95, loaded.EnemyUnits[0].CurrentHealth);
        }

        [TestMethod]
        public void EnemyAI_TakeTurn_ReturnsValidAction()
        {
            var state = new GameState();
            state.InitializeNewGame(Difficulty.Hard);
            var resolver = new ActionResolver(state);
            var ai = new EnemyAI(state, resolver);

            var enemy = state.EnemyUnits[0];
            string action = ai.TakeTurn(enemy);

            Assert.IsTrue(action == "Attack" || action == "Walk" || action == "None");
        }
    }
}