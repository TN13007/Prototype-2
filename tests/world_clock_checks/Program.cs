internal static class Program
{
    private static int Main()
    {
        try
        {
            TestInitialTime();
            TestMinuteAndHourAdvance();
            TestDayRollover();
            TestZeroAdvance();
            TestTimeChangedNotification();
            TestZeroAdvanceDoesNotNotify();
            TestInvalidInitialHour();
            TestNegativeInitialHour();
            TestInvalidInitialMinute();
            TestNegativeInitialMinute();
            TestNegativeAdvance();
            TestOverflowDoesNotChangeTimeOrNotify();
            TestFirstDayScenarioRejectsNullClock();
            TestFirstDayScenarioProgressesEveryStep();

            Console.WriteLine("All deterministic checks passed.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static void TestInitialTime()
    {
        WorldClock clock = new(8, 30);

        AssertEqual(510L, clock.TotalMinutes, "Initial total minutes");
        AssertEqual(1L, clock.DayNumber, "Initial day");
        AssertEqual(8, clock.Hour, "Initial hour");
        AssertEqual(30, clock.Minute, "Initial minute");
    }

    private static void TestMinuteAndHourAdvance()
    {
        WorldClock clock = new(8, 50);
        clock.AdvanceMinutes(25);

        AssertEqual(555L, clock.TotalMinutes, "Total minutes after normal advance");
        AssertEqual(1L, clock.DayNumber, "Day after normal advance");
        AssertEqual(9, clock.Hour, "Hour after normal advance");
        AssertEqual(15, clock.Minute, "Minute after normal advance");
    }

    private static void TestDayRollover()
    {
        WorldClock clock = new(23, 50);
        clock.AdvanceMinutes(20);

        AssertEqual(2L, clock.DayNumber, "Day after midnight");
        AssertEqual(0, clock.Hour, "Hour after midnight");
        AssertEqual(10, clock.Minute, "Minute after midnight");

        clock.AdvanceMinutes(2 * 24 * 60);
        AssertEqual(4L, clock.DayNumber, "Day after multiple full days");
    }

    private static void TestZeroAdvance()
    {
        WorldClock clock = new(12, 0);
        clock.AdvanceMinutes(0);

        AssertEqual(1L, clock.DayNumber, "Day after zero advance");
        AssertEqual(12, clock.Hour, "Hour after zero advance");
        AssertEqual(0, clock.Minute, "Minute after zero advance");
    }

    private static void TestTimeChangedNotification()
    {
        WorldClock clock = new(8, 0);
        int notificationCount = 0;
        long previousTotalMinutes = -1;
        long currentTotalMinutes = -1;

        clock.TimeChanged += (previous, current) =>
        {
            notificationCount++;
            previousTotalMinutes = previous;
            currentTotalMinutes = current;
        };

        clock.AdvanceMinutes(5 * 60);

        AssertEqual(1, notificationCount, "Notification count after multi-hour advance");
        AssertEqual(480L, previousTotalMinutes, "Previous total minutes in notification");
        AssertEqual(780L, currentTotalMinutes, "Current total minutes in notification");
        AssertEqual(13, clock.Hour, "Clock hour after notification");
    }

    private static void TestZeroAdvanceDoesNotNotify()
    {
        WorldClock clock = new(8, 0);
        int notificationCount = 0;
        clock.TimeChanged += (_, _) => notificationCount++;

        clock.AdvanceMinutes(0);

        AssertEqual(0, notificationCount, "Notification count after zero advance");
    }

    private static void TestInvalidInitialHour()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new WorldClock(24, 0),
            "An initial hour of 24 must be rejected."
        );
    }

    private static void TestNegativeInitialHour()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new WorldClock(-1, 0),
            "A negative initial hour must be rejected."
        );
    }

    private static void TestInvalidInitialMinute()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new WorldClock(0, 60),
            "An initial minute of 60 must be rejected."
        );
    }

    private static void TestNegativeInitialMinute()
    {
        AssertThrows<ArgumentOutOfRangeException>(
            () => _ = new WorldClock(0, -1),
            "A negative initial minute must be rejected."
        );
    }

    private static void TestNegativeAdvance()
    {
        WorldClock clock = new(10, 0);

        AssertThrows<ArgumentOutOfRangeException>(
            () => clock.AdvanceMinutes(-1),
            "A negative time advance must be rejected."
        );
        AssertEqual(600L, clock.TotalMinutes, "Time after rejected negative advance");
    }

    private static void TestOverflowDoesNotChangeTimeOrNotify()
    {
        WorldClock clock = new(0, 0);
        int notificationCount = 0;
        clock.TimeChanged += (_, _) => notificationCount++;

        clock.AdvanceMinutes(long.MaxValue);

        AssertThrows<OverflowException>(
            () => clock.AdvanceMinutes(1),
            "Time overflow must be rejected."
        );

        AssertEqual(long.MaxValue, clock.TotalMinutes, "Time after rejected overflow");
        AssertEqual(1, notificationCount, "Notification count after rejected overflow");
    }


    private sealed record ScenarioStepExpectation(
        string Text,
        string ActionLabel,
        long DayNumber,
        int Hour,
        int Minute
    );

    private static readonly ScenarioStepExpectation[] ScenarioSteps =
    [
        new("Bạn đã thức dậy. Một ngày mới bắt đầu. Mẹ đã chuẩn bị bữa sáng.", "Ăn sáng", 1, 7, 30),
        new("Bạn ăn sáng xong. Bạn quyết định đến khu luyện tập của mạo hiểm giả.", "Luyện kiếm", 1, 10, 30),
        new("Buổi luyện kiếm kết thúc. Bạn trở về nhà và trò chuyện với mẹ.", "Trò chuyện với mẹ", 1, 10, 45),
        new("Mẹ nhờ bạn hái thảo dược. Bà cần chúng để chuẩn bị thuốc.", "Nhận lời mẹ", 1, 10, 45),
        new("Bạn đã nhận lời giúp mẹ. Bây giờ bạn có thể đi hái thảo dược.", "Đi hái thảo dược", 1, 16, 45),
        new("Bạn đã thu thập đủ thảo dược cần thiết.", "Trở về nhà", 1, 17, 45),
        new("Bạn trở về nhà. Mẹ đang chờ để nhận số thảo dược.", "Đưa thảo dược cho mẹ", 1, 18, 0),
        new("Bạn đưa thảo dược cho mẹ. Bà cảm ơn bạn.", "Ăn tối", 1, 19, 0),
        new("Hai mẹ con dùng bữa tối. Một ngày dài sắp kết thúc.", "Đi ngủ", 2, 3, 0)
    ];

    private static void TestFirstDayScenarioRejectsNullClock()
    {
        AssertThrows<ArgumentNullException>(
            () => _ = new FirstDayScenario(null!),
            "A scenario must reject a null WorldClock."
        );
    }

    private static void TestFirstDayScenarioProgressesEveryStep()
    {
        WorldClock clock = new(7, 0);
        FirstDayScenario scenario = new(clock);

        AssertEqual(false, scenario.IsComplete, "Scenario initial completion state");

        foreach (ScenarioStepExpectation step in ScenarioSteps)
        {
            AssertEqual(step.Text, scenario.CurrentText, $"Scenario text before {step.ActionLabel}");
            AssertEqual(step.ActionLabel, scenario.CurrentActionLabel, $"Current action before {step.ActionLabel}");

            scenario.SelectCurrentAction();

            AssertEqual(step.DayNumber, clock.DayNumber, $"Day after {step.ActionLabel}");
            AssertEqual(step.Hour, clock.Hour, $"Hour after {step.ActionLabel}");
            AssertEqual(step.Minute, clock.Minute, $"Minute after {step.ActionLabel}");
        }

        AssertEqual(true, scenario.IsComplete, "Scenario completion state");
        AssertEqual("Bạn đã đi ngủ. Kịch bản hoàn thành!", scenario.CurrentText, "Scenario completion text");
        AssertEqual<string?>(null, scenario.CurrentActionLabel, "Action after scenario completion");
        AssertEqual(2L, clock.DayNumber, "Final scenario day");
        AssertEqual(3, clock.Hour, "Final scenario hour");
        AssertEqual(0, clock.Minute, "Final scenario minute");

        AssertThrows<InvalidOperationException>(
            scenario.SelectCurrentAction,
            "A completed scenario must not accept another action."
        );

        AssertEqual(2L, clock.DayNumber, "Day after rejected post-completion action");
        AssertEqual(3, clock.Hour, "Hour after rejected post-completion action");
        AssertEqual(0, clock.Minute, "Minute after rejected post-completion action");
    }

    private static void AssertThrows<TException>(Action action, string failureMessage)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException(failureMessage);
    }

    private static void AssertEqual<T>(T expected, T actual, string description)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException(
                $"{description}: expected {expected}, got {actual}."
            );
        }
    }
}
