namespace OtoGPT.Domain.MaintenanceReminders;

/// <summary>All reminder dates are Türkiye dates (Europe/Istanbul), whatever the server time zone is (AC-4).</summary>
public static class TurkeyClock
{
    // Türkiye has been on fixed UTC+3 since 2016; the fallback keeps containers without tzdata working (review finding).
    private static readonly TimeZoneInfo Istanbul = Resolve();

    private static TimeZoneInfo Resolve()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul"); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.CreateCustomTimeZone("Europe/Istanbul", TimeSpan.FromHours(3), "Türkiye", "TRT"); }
    }

    public static DateOnly Today(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Istanbul).DateTime);
    }
}
