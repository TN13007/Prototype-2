using System;
using Godot;

/// <summary>
/// Presents and advances the first-day scenario.
/// </summary>
public partial class Main : Control
{
    private WorldClock? _worldClock;
    private FirstDayScenario? _scenario;

    public override void _Ready()
    {
        _worldClock = new WorldClock(7, 0);
        _scenario = new FirstDayScenario(_worldClock);

        GetNode<Button>("%ActionButton").Pressed += OnActionPressed;
        UpdateView();
    }

    private void OnActionPressed()
    {
        FirstDayScenario scenario = _scenario
            ?? throw new InvalidOperationException("FirstDayScenario has not been initialized.");

        if (scenario.IsComplete)
        {
            return;
        }

        scenario.SelectCurrentAction();
        UpdateView();
    }

    private void UpdateView()
    {
        WorldClock clock = _worldClock
            ?? throw new InvalidOperationException("WorldClock has not been initialized.");
        FirstDayScenario scenario = _scenario
            ?? throw new InvalidOperationException("FirstDayScenario has not been initialized.");

        GetNode<Label>("%DayLabel").Text = $"Ngày {clock.DayNumber}";
        GetNode<Label>("%TimeLabel").Text = $"{clock.Hour:00}:{clock.Minute:00}";
        GetNode<RichTextLabel>("%StoryText").Text = scenario.CurrentText;

        Button actionButton = GetNode<Button>("%ActionButton");
        actionButton.Visible = !scenario.IsComplete;
        if (!scenario.IsComplete)
        {
            actionButton.Text = scenario.CurrentActionLabel
                ?? throw new InvalidOperationException("An active scenario step must have an action.");
        }

        Label statusLabel = GetNode<Label>("%StatusLabel");
        statusLabel.Visible = scenario.IsComplete;
        if (scenario.IsComplete)
        {
            statusLabel.Text = "KỊCH BẢN HOÀN THÀNH";
        }
    }
}
