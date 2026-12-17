using Godot;

/// <summary>
/// Presents and advances the first-day scenario.
/// </summary>
public partial class Main : Control
{
    private Label _dayLabel = null!;
    private Label _timeLabel = null!;
    private RichTextLabel _storyText = null!;
    private Button _actionButton = null!;
    private Label _statusLabel = null!;

    private WorldClock _worldClock = null!;
    private FirstDayScenario _scenario = null!;

    public override void _Ready()
    {
        _dayLabel = GetNode<Label>("%DayLabel");
        _timeLabel = GetNode<Label>("%TimeLabel");
        _storyText = GetNode<RichTextLabel>("%StoryText");
        _actionButton = GetNode<Button>("%ActionButton");
        _statusLabel = GetNode<Label>("%StatusLabel");

        _worldClock = new WorldClock(7, 0);
        _scenario = new FirstDayScenario(_worldClock);

        _actionButton.Pressed += OnActionPressed;

        UpdateView();
    }

    private void OnActionPressed()
    {
        if (_scenario.IsComplete)
        {
            return;
        }

        _scenario.SelectCurrentAction();
        UpdateView();
    }

    private void UpdateView()
    {
        _dayLabel.Text = $"Ngày {_worldClock.DayNumber}";
        _timeLabel.Text = $"{_worldClock.Hour:00}:{_worldClock.Minute:00}";
        _storyText.Text = _scenario.CurrentText;

        _actionButton.Visible = !_scenario.IsComplete;
        if (!_scenario.IsComplete)
        {
            _actionButton.Text = _scenario.CurrentActionLabel!;
        }

        _statusLabel.Visible = _scenario.IsComplete;
        if (_scenario.IsComplete)
        {
            _statusLabel.Text = "KỊCH BẢN HOÀN THÀNH";
        }
    }
}
