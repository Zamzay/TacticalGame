using TacticalGame.Core.Game;
using TacticalGame.Core.Serialization;
using TacticalGame.Core.Units;
using TacticalGame.AI;

namespace TacticalGame.WinForms.Controllers
{
    public class GameController
    {
        public GameState State { get; private set; }
        public TurnManager TurnManager { get; private set; }
        public ActionResolver ActionResolver { get; private set; }
        public EnemyAI AI { get; private set; }

        public Unit? SelectedUnit { get; private set; }
        public List<(int X, int Y)> AvailableMoves { get; private set; } = new();

        public GameController()
        {
            State = new GameState();
            TurnManager = new TurnManager(State);
            ActionResolver = new ActionResolver(State);
            AI = new EnemyAI(State, ActionResolver);
            State.InitializeNewGame();
        }

        public void NewGame()
        {
            State.InitializeNewGame();
            SelectedUnit = null;
            AvailableMoves.Clear();
        }

        // Выбор юнита или действие по клику
        public bool HandleCellClick(int x, int y)
        {
            if (State.IsGameOver || !State.IsPlayerTurn) return false;

            var clickedUnit = State.Board.GetUnitAt(x, y);

            if (SelectedUnit == null)
            {
                if (clickedUnit != null && State.PlayerUnits.Contains(clickedUnit))
                {
                    SelectedUnit = clickedUnit;
                    AvailableMoves = !SelectedUnit.HasMoved
                        ? ActionResolver.GetAvailableMoves(SelectedUnit)
                        : new List<(int X, int Y)>();
                    return true;
                }
                return false;
            }

            // Атака
            if (clickedUnit != null && State.EnemyUnits.Contains(clickedUnit))
            {
                if (ActionResolver.TryAttackUnit(SelectedUnit, clickedUnit))
                {
                    SelectedUnit = null;
                    AvailableMoves.Clear();
                    TurnManager.CheckTurnEnd();
                    return true;
                }
            }
            // Перемещение
            else if (AvailableMoves.Contains((x, y)))
            {
                if (ActionResolver.TryMoveUnit(SelectedUnit, x, y))
                {
                    SelectedUnit = null;
                    AvailableMoves.Clear();
                    TurnManager.CheckTurnEnd();
                    return true;
                }
            }
            else
            {
                SelectedUnit = null;
                AvailableMoves.Clear();
            }

            return false;
        }

        public void EndTurn()
        {
            if (!State.IsPlayerTurn || State.IsGameOver) return;
            SelectedUnit = null;
            AvailableMoves.Clear();
            TurnManager.EndTurn();
        }

        // Сохранение/загрузка
        public string SerializeGame() => GameSerializer.Serialize(State.CreateSaveData());
        public void DeserializeGame(string json)
        {
            var data = GameSerializer.Deserialize(json);
            if (data != null)
            {
                State.LoadFromSaveData(data);
                SelectedUnit = null;
                AvailableMoves.Clear();
            }
        }

        public void NewGame(Difficulty difficulty = Difficulty.Normal)
        {
            State.InitializeNewGame(difficulty);
            SelectedUnit = null;
            AvailableMoves.Clear();
        }
    }
}