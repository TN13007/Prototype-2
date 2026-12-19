using System;
using System.Linq;

/// <summary>
/// Coordinates availability, validation and execution of the current player actions.
/// State changes remain owned by PlayerState and elapsed time remains owned by WorldClock.
/// </summary>
public sealed class PlayerActionService
{
    private readonly PlayerState _playerState;
    private readonly WorldClock _worldClock;

    public PlayerActionService(PlayerState playerState, WorldClock worldClock)
    {
        ArgumentNullException.ThrowIfNull(playerState);
        ArgumentNullException.ThrowIfNull(worldClock);

        _playerState = playerState;
        _worldClock = worldClock;
    }

    public PlayerActionDefinition[] GetAvailableActions()
    {
        return PlayerActionCatalog.Actions
            .Where(IsAvailable)
            .ToArray();
    }

    public PlayerActionResult TryExecute(string actionId)
    {
        if (string.IsNullOrWhiteSpace(actionId))
        {
            return Rejected("Hành động không hợp lệ.");
        }

        PlayerActionDefinition? action = PlayerActionCatalog.Actions
            .FirstOrDefault(candidate => candidate.Id == actionId);

        if (action is null)
        {
            return Rejected("Hành động này không tồn tại.");
        }

        if (!IsAvailable(action))
        {
            return Rejected("Hiện tại bạn chưa thể thực hiện hành động này.");
        }

        if (!_playerState.CanApplyOutcome(action.TrainingChange, action.FatigueChange))
        {
            return Rejected("Trạng thái hiện tại không thể nhận kết quả của hành động này.");
        }

        try
        {
            _ = checked(_worldClock.TotalMinutes + action.DurationMinutes);
        }
        catch (OverflowException)
        {
            return Rejected("Không thể tiếp tục vì thời gian đã vượt giới hạn.");
        }

        _playerState.ApplyOutcome(action.TrainingChange, action.FatigueChange);
        _worldClock.AdvanceMinutes(action.DurationMinutes);

        return new PlayerActionResult(true, action.ResultText, action.DurationMinutes);
    }

    private bool IsAvailable(PlayerActionDefinition action)
    {
        return _playerState.Fatigue >= action.MinimumFatigue
            && _playerState.Fatigue <= action.MaximumFatigue;
    }

    private static PlayerActionResult Rejected(string message)
    {
        return new PlayerActionResult(false, message, 0);
    }
}

/// <summary>
/// Reports whether an action was accepted and the outcome presented to the player.
/// </summary>
public sealed record PlayerActionResult(
    bool Succeeded,
    string Message,
    long TimeCostMinutes
);
