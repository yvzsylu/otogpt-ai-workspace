namespace OtoGPT.Domain.MaintenanceReminders;

/// <summary>Pure due-date logic for maintenance reminders (spec §4, ADR 0003). No I/O, no clock: "today" is passed in.</summary>
public static class DueCalculator
{
    public const int OdometerStaleAfterDays = 60;
    public const int SeasonGraceDays = 14;

    /// <summary>km- and/or month-based types (periodic maintenance, oil change): the earlier limit wins.</summary>
    public static DueResult ForInterval(ReminderRule rule, DateOnly lastDoneDate, int? lastDoneKm,
        IReadOnlyList<OdometerReading> readings, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(readings);
        if (rule.IntervalKm is null && rule.IntervalMonths is null)
            throw new ArgumentException("An interval rule needs IntervalKm and/or IntervalMonths.", nameof(rule));

        DateOnly? dateLimit = rule.IntervalMonths is { } months ? lastDoneDate.AddMonths(months) : null;

        // The newest known km: the newest reading, or the km at the last service.
        var latest = readings.OrderBy(r => r.Date).LastOrDefault()
                     ?? (lastDoneKm is { } km ? new OdometerReading(lastDoneDate, km) : null);

        int? dueKm = lastDoneKm is { } doneKm && rule.IntervalKm is { } intervalKm ? doneKm + intervalKm : null;
        DateOnly? kmLimit = null;
        if (dueKm is { } target && latest is not null)
        {
            var remaining = target - latest.Km;
            var (kmPerDay, _) = KmPerDayEstimator.Estimate(readings);
            if (remaining <= 0) kmLimit = latest.Date;
            else if (kmPerDay > 0) kmLimit = latest.Date.AddDays((int)Math.Ceiling(remaining / kmPerDay));
        }

        var kmWins = kmLimit is { } k && (dateLimit is null || k < dateLimit.Value);
        var dueDate = kmWins ? kmLimit!.Value
            : dateLimit ?? throw new ArgumentException("No km data for a km-only rule.", nameof(lastDoneKm));

        var needsKm = latest is null || today.DayNumber - latest.Date.DayNumber > OdometerStaleAfterDays;

        return new DueResult(dueDate, dueKm, kmWins ? DueTrigger.Km : DueTrigger.Date,
            StatusFor(dueDate, rule.LeadDays, today), IsEstimate: kmWins, NeedsOdometerUpdate: needsKm);
    }

    /// <summary>Fixed-date types (inspection, insurance renewal).</summary>
    public static DueResult ForFixedDate(ReminderRule rule, DateOnly dueDate, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new DueResult(dueDate, null, DueTrigger.Date, StatusFor(dueDate, rule.LeadDays, today),
            IsEstimate: false, NeedsOdometerUpdate: false);
    }

    /// <summary>Seasonal tire change: winter from 15 Nov, summer from 1 Apr; due within 14 days of the season start.</summary>
    public static DueResult ForSeason(DateOnly today)
    {
        var seasonStart = new[]
            {
                new DateOnly(today.Year - 1, 11, 15),
                new DateOnly(today.Year, 4, 1),
                new DateOnly(today.Year, 11, 15),
            }
            .Where(start => start <= today)
            .Max();

        var dueDate = seasonStart.AddDays(SeasonGraceDays);
        var status = today <= dueDate ? ReminderStatus.Due : ReminderStatus.Overdue;
        return new DueResult(dueDate, null, DueTrigger.Season, status, IsEstimate: false, NeedsOdometerUpdate: false);
    }

    private static ReminderStatus StatusFor(DateOnly dueDate, int leadDays, DateOnly today) =>
        today > dueDate ? ReminderStatus.Overdue
        : today >= dueDate.AddDays(-leadDays) ? ReminderStatus.Due
        : ReminderStatus.Upcoming;
}
