using System;
using Godot;

/// <summary>
/// Presents the current player state and the actions currently available to the player.
/// </summary>
public partial class Main : Control
{
    private WorldClock? _worldClock;
    private PlayerState? _playerState;
    private PlayerActionService? _actionService;
    private VBoxContainer? _actionList;

    public override void _Ready()
    {
        _worldClock = new WorldClock(7, 0);
        _playerState = new PlayerState();
        _actionService = new PlayerActionService(_playerState, _worldClock);
        _actionList = GetNode<VBoxContainer>("%ActionList");

        UpdateView("Bạn vừa thức dậy. Hôm nay bạn có thể tự chọn việc mình muốn làm.");
    }

    private void OnActionPressed(string actionId)
    {
        PlayerActionService actionService = _actionService
            ?? throw new InvalidOperationException("PlayerActionService has not been initialized.");

        PlayerActionResult result = actionService.TryExecute(actionId);
        UpdateView(result.Message);
    }

    private void UpdateView(string storyText)
    {
        WorldClock clock = _worldClock
            ?? throw new InvalidOperationException("WorldClock has not been initialized.");
        PlayerState playerState = _playerState
            ?? throw new InvalidOperationException("PlayerState has not been initialized.");
        PlayerActionService actionService = _actionService
            ?? throw new InvalidOperationException("PlayerActionService has not been initialized.");
        VBoxContainer actionList = _actionList
            ?? throw new InvalidOperationException("ActionList has not been initialized.");

        GetNode<Label>("%DayLabel").Text = $"Ngày {clock.DayNumber}";
        GetNode<Label>("%TimeLabel").Text = $"{clock.Hour:00}:{clock.Minute:00}";
        GetNode<Label>("%TrainingLabel").Text = $"Luyện tập: {playerState.Training}";
        GetNode<Label>("%FatigueLabel").Text =
            $"Mệt mỏi: {playerState.Fatigue}/{PlayerState.MaximumFatigue}";
        GetNode<RichTextLabel>("%StoryText").Text = storyText;

        foreach (Node child in actionList.GetChildren())
        {
            actionList.RemoveChild(child);
            child.QueueFree();
        }

        foreach (PlayerActionDefinition action in actionService.GetAvailableActions())
        {
            Button button = new()
            {
                Text = $"{action.Label} · {action.DurationMinutes} phút"
            };
            button.Pressed += () => OnActionPressed(action.Id);
            actionList.AddChild(button);
        }
    }
}
