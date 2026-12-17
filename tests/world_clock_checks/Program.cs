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
            TestFirstDayScenarioStartsAtWakeUp();
            TestFirstDayScenarioKeepsActionsLinear();
            TestFirstDayScenarioCompletesAfterSleep();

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

    private static void TestFirstDayScenarioStartsAtWakeUp()
    {
        WorldClock clock = new(7, 0);
        FirstDayScenario scenario = new(clock);

        AssertEqual(false, scenario.IsComplete, "Scenario initial completion state");
        AssertEqual(
            "Bạn đã thức dậy. Một ngày mới bắt đầu. Mẹ đã chuẩn bị bữa sáng.",
            scenario.CurrentText,
            "Scenario initial text"
        );
        AssertEqual("Ăn sáng", scenario.CurrentActionLabel, "Scenario initial action");
        AssertEqual(7, clock.Hour, "Scenario initial hour");
        AssertEqual(0, clock.Minute, "Scenario initial minute");
    }

    private static void TestFirstDayScenarioKeepsActionsLinear()
    {
        WorldClock clock = new(7, 0);
        FirstDayScenario scenario = new(clock);

        scenario.SelectCurrentAction();
        AssertEqual("Luyện kiếm", scenario.CurrentActionLabel, "Action after breakfast");
        AssertEqual(7, clock.Hour, "Hour after breakfast");
        AssertEqual(30, clock.Minute, "Minute after breakfast");

        scenario.SelectCurrentAction();
        AssertEqual("Trò chuyện với mẹ", scenario.CurrentActionLabel, "Action after training");

        scenario.SelectCurrentAction();
        AssertEqual("Nhận lời mẹ", scenario.CurrentActionLabel, "Action after talking to mother");
        AssertEqual(10, clock.Hour, "Hour after talking to mother");
        AssertEqual(45, clock.Minute, "Minute after talking to mother");

        scenario.SelectCurrentAction();
        AssertEqual(
            "Đi hái thảo dược",
            scenario.CurrentActionLabel,
            "Gathering action after accepting mother's request"
        );
        AssertEqual(10, clock.Hour, "Hour after accepting request");
        AssertEqual(45, clock.Minute, "Minute after accepting request");
    }

    private static void TestFirstDayScenarioCompletesAfterSleep()
    {
        WorldClock clock = new(7, 0);
        FirstDayScenario scenario = new(clock);

        while (!scenario.IsComplete)
        {
            scenario.SelectCurrentAction();
        }

        AssertEqual(true, scenario.IsComplete, "Scenario completion state");
        AssertEqual<string?>(null, scenario.CurrentActionLabel, "Action after scenario completion");
        AssertEqual(
            "Bạn đã đi ngủ. Kịch bản hoàn thành!",
            scenario.CurrentText,
            "Scenario completion text"
        );
        AssertEqual(2L, clock.DayNumber, "Day after sleeping");
        AssertEqual(3, clock.Hour, "Hour after sleeping");
        AssertEqual(0, clock.Minute, "Minute after sleeping");

        AssertThrows<InvalidOperationException>(
            scenario.SelectCurrentAction,
            "A completed scenario must not accept another action."
        );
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
