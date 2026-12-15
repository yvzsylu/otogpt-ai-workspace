namespace OtoGPT.Domain.MaintenanceReminders;

public static class KmPerDayEstimator
{
    public const double DefaultKmPerDay = 40;
    public const int MinDaysBetweenReadings = 7;

    /// <summary>
    /// Estimates daily km from the newest reading and the newest earlier reading that is at least 7 days older.
    /// Falls back to <see cref="DefaultKmPerDay"/> when there is no such pair.
    /// </summary>
    /// <exception cref="ArgumentException">When km decreases over time (bad input must not produce a due date).</exception>
    public static (double KmPerDay, bool IsDefault) Estimate(IReadOnlyList<OdometerReading> readings)
    {
        ArgumentNullException.ThrowIfNull(readings);
        var ordered = readings.OrderBy(r => r.Date).ToList();

        for (var i = 1; i < ordered.Count; i++)
        {
            if (ordered[i].Km < ordered[i - 1].Km)
                throw new ArgumentException("Odometer readings must not decrease over time.", nameof(readings));
        }

        if (ordered.Count < 2) return (DefaultKmPerDay, true);

        var newest = ordered[^1];
        var older = ordered.LastOrDefault(r => newest.Date.DayNumber - r.Date.DayNumber >= MinDaysBetweenReadings);
        if (older is null) return (DefaultKmPerDay, true);

        var days = newest.Date.DayNumber - older.Date.DayNumber;
        return ((newest.Km - older.Km) / (double)days, false);
    }
}
