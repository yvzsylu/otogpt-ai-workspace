namespace OtoGPT.Domain.MaintenanceReminders;

/// <summary>Pure due-date logic for maintenance reminders (spec §4, ADR 0003). No I/O, no clock: "today" is passed in.</summary>
public static class DueCalculator
{
    public const int OdometerStaleAfterDays = 60;
    public const int SeasonGraceDays = 14;

    /// <summary>km- and/or month-based types (periodic maintenance, oil change): the earlier limit wins.</summary>
    public static DueResult ForInterval(ReminderRule rule, DateOnly lastDoneDate, int? lastDoneKm,
        IReadOnlyList<OdometerReading> readings, DateOnly today)
        => throw new NotImplementedException();

    /// <summary>Fixed-date types (inspection, insurance renewal).</summary>
    public static DueResult ForFixedDate(ReminderRule rule, DateOnly dueDate, DateOnly today)
        => throw new NotImplementedException();

    /// <summary>Seasonal tire change: winter from 15 Nov, summer from 1 Apr; due within 14 days of the season start.</summary>
    public static DueResult ForSeason(DateOnly today)
        => throw new NotImplementedException();
}
