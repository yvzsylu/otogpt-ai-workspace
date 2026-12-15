namespace OtoGPT.Domain.MaintenanceReminders;

/// <summary>All reminder dates are Türkiye dates (Europe/Istanbul), whatever the server time zone is (AC-4).</summary>
public static class TurkeyClock
{
    private static readonly TimeZoneInfo Istanbul = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    public static DateOnly Today(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Istanbul).DateTime);
    }
}
