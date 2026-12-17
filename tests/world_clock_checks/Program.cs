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
            TestInvalidInitialHour();
            TestInvalidInitialMinute();
            TestNegativeAdvance();
            TestOverflow();

            Console.WriteLine("All WorldClock checks passed.");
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

        AssertEqual(1L, clock.DayNumber, "Initial day");
        AssertEqual(8, clock.Hour, "Initial hour");
        AssertEqual(30, clock.Minute, "Initial minute");
    }

    private static void TestMinuteAndHourAdvance()
    {
        WorldClock clock = new(8, 50);
        clock.AdvanceMinutes(25);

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

    private static void TestInvalidInitialHour()
    {
        try
        {
            _ = new WorldClock(24, 0);
        }
        catch (ArgumentOutOfRangeException)
        {
            return;
        }

        throw new InvalidOperationException("An initial hour of 24 must be rejected.");
    }

    private static void TestInvalidInitialMinute()
    {
        try
        {
            _ = new WorldClock(0, 60);
        }
        catch (ArgumentOutOfRangeException)
        {
            return;
        }

        throw new InvalidOperationException("An initial minute of 60 must be rejected.");
    }

    private static void TestNegativeAdvance()
    {
        WorldClock clock = new(10, 0);

        try
        {
            clock.AdvanceMinutes(-1);
        }
        catch (ArgumentOutOfRangeException)
        {
            return;
        }

        throw new InvalidOperationException("A negative time advance must be rejected.");
    }

    private static void TestOverflow()
    {
        WorldClock clock = new(0, 0);
        clock.AdvanceMinutes(long.MaxValue);

        try
        {
            clock.AdvanceMinutes(1);
        }
        catch (OverflowException)
        {
            return;
        }

        throw new InvalidOperationException("Time overflow must be rejected.");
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
