using OtoGPT.Domain.MaintenanceReminders;

namespace OtoGPT.Domain.Tests.MaintenanceReminders;

public class KmPerDayEstimatorTests
{
    private static DateOnly D(int y, int m, int d) => new(y, m, d);

    [Fact]
    public void Uses_the_default_without_two_readings_at_least_7_days_apart()
    {
        Assert.Equal((40d, true), KmPerDayEstimator.Estimate([]));
        Assert.Equal((40d, true), KmPerDayEstimator.Estimate([new(D(2026, 1, 1), 10_000)]));
        Assert.Equal((40d, true), KmPerDayEstimator.Estimate([new(D(2026, 1, 1), 10_000), new(D(2026, 1, 5), 10_400)]));
    }

    [Fact]
    public void Uses_the_newest_pair_of_readings_at_least_7_days_apart()
    {
        OdometerReading[] readings = [new(D(2026, 1, 1), 10_000), new(D(2026, 1, 31), 11_500), new(D(2026, 2, 2), 11_600)];

        // Newest = 2 Feb (11,600). Newest reading ≥ 7 days earlier = 1 Jan (10,000): 1,600 km / 32 days = 50.
        Assert.Equal((50d, false), KmPerDayEstimator.Estimate(readings));
    }

    [Fact]
    public void Rejects_decreasing_km()
    {
        OdometerReading[] readings = [new(D(2026, 1, 1), 20_000), new(D(2026, 2, 1), 19_000)];

        Assert.Throws<ArgumentException>(() => KmPerDayEstimator.Estimate(readings));
    }
}
