/// <summary>
/// Tracks elapsed in-game time without depending on real-world time or the scene tree.
/// </summary>
public sealed class WorldClock
{
    private const long MinutesPerHour = 60;
    private const long MinutesPerDay = 24 * MinutesPerHour;

    private long _totalMinutes;

    public long TotalMinutes => _totalMinutes;

    public long DayNumber => (_totalMinutes / MinutesPerDay) + 1;

    public int Hour => (int)((_totalMinutes % MinutesPerDay) / MinutesPerHour);

    public int Minute => (int)(_totalMinutes % MinutesPerHour);

    /// <summary>
    /// Raised once after a successful non-zero advance.
    /// Parameters are the previous and current total elapsed in-game minutes.
    /// </summary>
    public event Action<long, long>? TimeChanged;

    public WorldClock(int initialHour, int initialMinute)
    {
        if (initialHour is < 0 or >= 24)
        {
            throw new ArgumentOutOfRangeException(nameof(initialHour));
        }

        if (initialMinute is < 0 or >= 60)
        {
            throw new ArgumentOutOfRangeException(nameof(initialMinute));
        }

        _totalMinutes = (initialHour * MinutesPerHour) + initialMinute;
    }

    public void AdvanceMinutes(long minutes)
    {
        if (minutes < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes));
        }

        if (minutes == 0)
        {
            return;
        }

        long previousTotalMinutes = _totalMinutes;
        _totalMinutes = checked(_totalMinutes + minutes);

        TimeChanged?.Invoke(previousTotalMinutes, _totalMinutes);
    }
}
