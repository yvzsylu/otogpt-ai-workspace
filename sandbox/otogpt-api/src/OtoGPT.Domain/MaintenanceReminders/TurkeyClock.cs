namespace OtoGPT.Domain.MaintenanceReminders;

/// <summary>All reminder dates are Türkiye dates (Europe/Istanbul), whatever the server time zone is (AC-4).</summary>
public static class TurkeyClock
{
    public static DateOnly Today(TimeProvider clock) => throw new NotImplementedException();
}
