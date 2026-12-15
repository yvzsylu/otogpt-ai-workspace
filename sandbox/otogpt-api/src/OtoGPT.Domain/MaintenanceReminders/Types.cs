namespace OtoGPT.Domain.MaintenanceReminders;

public enum ReminderType { PeriodicMaintenance, OilChange, SeasonalTire, Inspection, InsuranceRenewal }

/// <summary>Calculated status. Snoozed / done / disabled are user states stored on the reminder, not calculated here.</summary>
public enum ReminderStatus { Upcoming, Due, Overdue }

/// <summary>Which limit produced the due date.</summary>
public enum DueTrigger { Km, Date, Season }

/// <param name="LeadDays">How many days before the due date the reminder becomes <see cref="ReminderStatus.Due"/>.</param>
public sealed record ReminderRule(ReminderType Type, int? IntervalKm, int? IntervalMonths, int LeadDays);

public sealed record OdometerReading(DateOnly Date, int Km);

/// <param name="IsEstimate">True when the due date comes from an estimated km/day rate.</param>
/// <param name="NeedsOdometerUpdate">True when there is no km data or the newest reading is older than 60 days.</param>
public sealed record DueResult(
    DateOnly DueDate,
    int? DueKm,
    DueTrigger Trigger,
    ReminderStatus Status,
    bool IsEstimate,
    bool NeedsOdometerUpdate);
