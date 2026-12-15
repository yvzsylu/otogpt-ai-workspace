using OtoGPT.Domain.MaintenanceReminders;

namespace OtoGPT.Domain.Tests.MaintenanceReminders;

/// <summary>T02 · spec: docs/features/maintenance-reminders/spec.md §6 (AC-1 … AC-4). Fake data only.</summary>
public class DueCalculatorTests
{
    private static readonly ReminderRule Periodic = new(ReminderType.PeriodicMaintenance, IntervalKm: 15_000, IntervalMonths: 12, LeadDays: 30);
    private static readonly ReminderRule Inspection = new(ReminderType.Inspection, null, null, LeadDays: 30);
    private static DateOnly D(int y, int m, int d) => new(y, m, d);

    // AC-1: the earlier of the km and date limits wins, and the trigger says which one.
    [Fact]
    public void AC1_date_limit_wins_when_it_comes_before_the_estimated_km_limit()
    {
        // 50,000 km on 2026-01-10, no newer readings → default 40 km/day → 65,000 km on 2027-01-20 (375 days).
        var r = DueCalculator.ForInterval(Periodic, D(2026, 1, 10), 50_000, [], today: D(2026, 3, 1));

        Assert.Equal(D(2027, 1, 10), r.DueDate);
        Assert.Equal(DueTrigger.Date, r.Trigger);
        Assert.Equal(65_000, r.DueKm);
        Assert.False(r.IsEstimate);
    }

    [Fact]
    public void AC1_km_limit_wins_when_the_driver_drives_a_lot()
    {
        // 1,800 km in 30 days = 60 km/day. From 51,800 on 2026-02-09, 13,200 km left → 220 days → 2026-09-17.
        OdometerReading[] readings = [new(D(2026, 1, 10), 50_000), new(D(2026, 2, 9), 51_800)];

        var r = DueCalculator.ForInterval(Periodic, D(2026, 1, 10), 50_000, readings, today: D(2026, 3, 1));

        Assert.Equal(D(2026, 9, 17), r.DueDate);
        Assert.Equal(DueTrigger.Km, r.Trigger);
        Assert.True(r.IsEstimate);
    }

    // AC-2: no km at all → date only, and ask the user for km.
    [Fact]
    public void AC2_without_any_km_data_the_reminder_is_date_based_and_asks_for_km()
    {
        var r = DueCalculator.ForInterval(Periodic, D(2026, 1, 10), lastDoneKm: null, [], today: D(2026, 3, 1));

        Assert.Equal(D(2027, 1, 10), r.DueDate);
        Assert.Equal(DueTrigger.Date, r.Trigger);
        Assert.Null(r.DueKm);
        Assert.True(r.NeedsOdometerUpdate);
    }

    [Fact]
    public void AC2_a_reading_older_than_60_days_asks_for_a_km_update()
    {
        OdometerReading[] readings = [new(D(2026, 1, 10), 50_000)];

        var fresh = DueCalculator.ForInterval(Periodic, D(2026, 1, 10), 50_000, readings, today: D(2026, 3, 11)); // 60 days
        var stale = DueCalculator.ForInterval(Periodic, D(2026, 1, 10), 50_000, readings, today: D(2026, 3, 12)); // 61 days

        Assert.False(fresh.NeedsOdometerUpdate);
        Assert.True(stale.NeedsOdometerUpdate);
    }

    // AC-3: inspection on 2027-03-01 → due from 2027-01-30, overdue from 2027-03-02.
    [Theory]
    [InlineData(2027, 1, 29, ReminderStatus.Upcoming)]
    [InlineData(2027, 1, 30, ReminderStatus.Due)]
    [InlineData(2027, 3, 1, ReminderStatus.Due)]
    [InlineData(2027, 3, 2, ReminderStatus.Overdue)]
    public void AC3_inspection_status_follows_the_lead_window(int y, int m, int d, ReminderStatus expected)
    {
        var r = DueCalculator.ForFixedDate(Inspection, dueDate: D(2027, 3, 1), today: D(y, m, d));

        Assert.Equal(expected, r.Status);
        Assert.Equal(DueTrigger.Date, r.Trigger);
    }

    [Fact]
    public void Interval_status_uses_the_same_lead_window()
    {
        var due = DueCalculator.ForInterval(Periodic, D(2026, 1, 10), null, [], today: D(2026, 12, 11)); // 30 days before 2027-01-10
        var overdue = DueCalculator.ForInterval(Periodic, D(2026, 1, 10), null, [], today: D(2027, 1, 11));

        Assert.Equal(ReminderStatus.Due, due.Status);
        Assert.Equal(ReminderStatus.Overdue, overdue.Status);
    }

    [Fact]
    public void Edge_leap_day_plus_12_months_is_the_last_day_of_february()
    {
        var r = DueCalculator.ForInterval(Periodic, D(2024, 2, 29), null, [], today: D(2024, 3, 1));

        Assert.Equal(D(2025, 2, 28), r.DueDate);
    }

    // Seasonal tire: winter from 15 Nov, summer from 1 Apr, due within 14 days of the start.
    [Theory]
    [InlineData(2026, 11, 14, 2026, 4, 15, ReminderStatus.Overdue)]  // still summer season, the switch was due on 15 Apr
    [InlineData(2026, 11, 15, 2026, 11, 29, ReminderStatus.Due)]     // winter starts
    [InlineData(2026, 11, 29, 2026, 11, 29, ReminderStatus.Due)]
    [InlineData(2026, 11, 30, 2026, 11, 29, ReminderStatus.Overdue)]
    [InlineData(2027, 1, 10, 2026, 11, 29, ReminderStatus.Overdue)]  // winter crosses the year
    [InlineData(2027, 4, 1, 2027, 4, 15, ReminderStatus.Due)]        // summer starts
    [InlineData(2027, 3, 31, 2026, 11, 29, ReminderStatus.Overdue)]  // last day of winter
    public void Season_windows_and_year_boundary(int y, int m, int d, int dy, int dm, int dd, ReminderStatus expected)
    {
        var r = DueCalculator.ForSeason(D(y, m, d));

        Assert.Equal(D(dy, dm, dd), r.DueDate);
        Assert.Equal(expected, r.Status);
        Assert.Equal(DueTrigger.Season, r.Trigger);
    }

    // Branch coverage (review finding).
    private static readonly ReminderRule KmOnly = new(ReminderType.OilChange, IntervalKm: 10_000, IntervalMonths: null, LeadDays: 14);

    [Fact]
    public void Rule_without_any_interval_is_rejected()
    {
        var bad = new ReminderRule(ReminderType.OilChange, null, null, 14);
        Assert.Throws<ArgumentException>(() => DueCalculator.ForInterval(bad, D(2026, 1, 1), 10_000, [], D(2026, 2, 1)));
    }

    [Fact]
    public void Km_only_rule_without_any_km_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => DueCalculator.ForInterval(KmOnly, D(2026, 1, 1), null, [], D(2026, 2, 1)));
    }

    [Fact]
    public void Already_past_the_due_km_is_due_on_the_reading_date_and_overdue_after()
    {
        OdometerReading[] readings = [new(D(2026, 5, 1), 21_000)]; // last oil change at 10,000 → due at 20,000

        var r = DueCalculator.ForInterval(KmOnly, D(2026, 1, 1), 10_000, readings, today: D(2026, 5, 2));

        Assert.Equal(D(2026, 5, 1), r.DueDate);
        Assert.Equal(DueTrigger.Km, r.Trigger);
        Assert.Equal(ReminderStatus.Overdue, r.Status);
    }

    [Fact]
    public void A_car_that_did_not_move_uses_the_default_rate_instead_of_never()
    {
        OdometerReading[] readings = [new(D(2026, 1, 1), 10_000), new(D(2026, 2, 1), 10_000)];

        var r = DueCalculator.ForInterval(KmOnly, D(2026, 1, 1), 10_000, readings, today: D(2026, 2, 2));

        Assert.Equal(D(2026, 2, 1).AddDays(250), r.DueDate); // 10,000 km left / 40 km/day
        Assert.True(r.IsEstimate);
    }

    [Fact]
    public void A_reading_older_than_the_last_service_does_not_hide_the_service_km()
    {
        OdometerReading[] readings = [new(D(2025, 6, 1), 40_000)]; // before the service on 2026-01-10 at 50,000

        var r = DueCalculator.ForInterval(Periodic, D(2026, 1, 10), 50_000, readings, today: D(2026, 3, 1));

        // The service point is the newest km (50,000) and also feeds the rate: 10,000 km / 223 days ≈ 44.8 km/day
        // → 15,000 km left → 335 days → 2026-12-11, earlier than the 12-month limit.
        Assert.Equal(D(2026, 12, 11), r.DueDate);
        Assert.Equal(DueTrigger.Km, r.Trigger);
        Assert.Equal(65_000, r.DueKm);
        Assert.False(r.NeedsOdometerUpdate);
    }
}
