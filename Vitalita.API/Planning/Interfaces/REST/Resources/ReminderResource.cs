using Vitalita.API.Planning.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Interfaces.REST.Resources;

/// <summary>
///     Reminder of an older adult.
/// </summary>
/// <param name="Id">Reminder identifier.</param>
/// <param name="OlderAdultId">Older adult of the reminder.</param>
/// <param name="UserId">IAM user that created and receives it (from the token).</param>
/// <param name="RelatedRecordId">Appointment or exam that created it (<c>null</c> for a personal reminder).</param>
/// <param name="Type">Type of the reminder.</param>
/// <param name="Message">Text of the reminder.</param>
/// <param name="ScheduledAt">UTC instant when it must be shown.</param>
/// <param name="Status">State of the reminder.</param>
/// <param name="ReviewedAt">UTC instant when it was reviewed (<c>null</c> until then; set by the server).</param>
public record ReminderResource(
    int Id,
    int OlderAdultId,
    int UserId,
    int? RelatedRecordId,
    ReminderType Type,
    string Message,
    DateTime ScheduledAt,
    ReminderStatus Status,
    DateTime? ReviewedAt);
