using System;

/// <summary>
/// Runs the authored first-day scenario in a fixed sequence.
/// </summary>
public sealed class FirstDayScenario
{
    private sealed record ScenarioStep(string Text, string ActionLabel, long DurationMinutes);

    private static readonly ScenarioStep[] _steps =
    [
        new(
            "Bạn đã thức dậy. Một ngày mới bắt đầu. Mẹ đã chuẩn bị bữa sáng.",
            "Ăn sáng",
            30
        ),
        new(
            "Bạn ăn sáng xong. Bạn quyết định đến khu luyện tập của mạo hiểm giả.",
            "Luyện kiếm",
            180
        ),
        new(
            "Buổi luyện kiếm kết thúc. Bạn trở về nhà và trò chuyện với mẹ.",
            "Trò chuyện với mẹ",
            15
        ),
        new(
            "Mẹ nhờ bạn hái thảo dược. Bà cần chúng để chuẩn bị thuốc.",
            "Nhận lời mẹ",
            0
        ),
        new(
            "Bạn đã nhận lời giúp mẹ. Bây giờ bạn có thể đi hái thảo dược.",
            "Đi hái thảo dược",
            360
        ),
        new(
            "Bạn đã thu thập đủ thảo dược cần thiết.",
            "Trở về nhà",
            60
        ),
        new(
            "Bạn trở về nhà. Mẹ đang chờ để nhận số thảo dược.",
            "Đưa thảo dược cho mẹ",
            15
        ),
        new(
            "Bạn đưa thảo dược cho mẹ. Bà cảm ơn bạn.",
            "Ăn tối",
            60
        ),
        new(
            "Hai mẹ con dùng bữa tối. Một ngày dài sắp kết thúc.",
            "Đi ngủ",
            480
        )
    ];

    private const string _completionText = "Bạn đã đi ngủ. Kịch bản hoàn thành!";

    private readonly WorldClock _clock;
    private int _currentStepIndex;

    public string CurrentText =>
        IsComplete ? _completionText : _steps[_currentStepIndex].Text;

    public string? CurrentActionLabel =>
        IsComplete ? null : _steps[_currentStepIndex].ActionLabel;

    public bool IsComplete => _currentStepIndex >= _steps.Length;

    public FirstDayScenario(WorldClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _clock = clock;
    }

    /// <summary>
    /// Performs the only action available at the current step.
    /// </summary>
    public void SelectCurrentAction()
    {
        if (IsComplete)
        {
            throw new InvalidOperationException("The scenario is already complete.");
        }

        ScenarioStep step = _steps[_currentStepIndex];
        _clock.AdvanceMinutes(step.DurationMinutes);
        _currentStepIndex++;
    }
}
