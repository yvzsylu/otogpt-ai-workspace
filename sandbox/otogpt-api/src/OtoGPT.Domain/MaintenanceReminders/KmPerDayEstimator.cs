namespace OtoGPT.Domain.MaintenanceReminders;

public static class KmPerDayEstimator
{
    public const double DefaultKmPerDay = 40;
    public const int MinDaysBetweenReadings = 7;

    /// <summary>Estimates daily km from the two newest readings that are at least 7 days apart.</summary>
    public static (double KmPerDay, bool IsDefault) Estimate(IReadOnlyList<OdometerReading> readings)
        => throw new NotImplementedException();
}
