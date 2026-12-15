using OtoGPT.Domain.MaintenanceReminders;

namespace OtoGPT.Domain.Tests.MaintenanceReminders;

/// <summary>AC-4: dates are Europe/Istanbul dates regardless of the server time zone.</summary>
public class TurkeyClockTests
{
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    [Fact]
    public void AC4_21_30_utc_on_new_years_eve_is_already_the_next_day_in_turkey()
    {
        var clock = new FixedClock(new DateTimeOffset(2026, 12, 31, 21, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2027, 1, 1), TurkeyClock.Today(clock));
    }

    [Fact]
    public void AC4_20_59_utc_is_still_the_same_day_in_turkey()
    {
        var clock = new FixedClock(new DateTimeOffset(2026, 12, 31, 20, 59, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 12, 31), TurkeyClock.Today(clock));
    }
}
