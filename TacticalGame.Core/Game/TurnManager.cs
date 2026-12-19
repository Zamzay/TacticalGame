using TacticalGame.Core.Units;

namespace TacticalGame.Core.Game;

public class TurnManager
{
    private readonly GameState _state;

    public TurnManager(GameState state)
    {
        _state = state;
    }

    public void CheckTurnEnd()
    {
        if (_state.IsGameOver) return;

        var currentUnits = _state.IsPlayerTurn ? _state.PlayerUnits : _state.EnemyUnits;

        if (_state.AllUnitsFinished(currentUnits))
        {
            EndTurn();
        }
    }

    public void EndTurn()
    {
        if (_state.IsPlayerTurn)
        {
            _state.IsPlayerTurn = false;
            _state.Log("Ход переходит к противнику.");
        }
        else
        {
            _state.IsPlayerTurn = true;
            _state.CurrentRound++;
            _state.Log($"Начался раунд {_state.CurrentRound}.");
        }

        var nextUnits = _state.IsPlayerTurn ? _state.PlayerUnits : _state.EnemyUnits;
        foreach (var unit in nextUnits)
        {
            if (unit.IsAlive) unit.ResetTurn();
        }
    }
}