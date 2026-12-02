using System.ComponentModel.DataAnnotations;
using Vitalita.API.Planning.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST</c> and <c>PUT</c> <c>/reminders</c>. <c>id</c>, <c>userId</c> and <c>reviewedAt</c> sent by the
///     client are ignored: the author comes from the token and the review instant is set by the server.
/// </summary>
/// <param name="OlderAdultId">Older adult of the reminder (required).</param>
/// <param name="Type"><c>Appointment</c>, <c>Medication</c>, <c>Therapy</c>, <c>ExamResult</c> or <c>Other</c> (required).</param>
/// <param name="Message">Text of the reminder (required, up to 500 characters).</param>
/// <param name="ScheduledAt">UTC instant when it must be shown (required; not in the past for a new or rescheduled reminder).</param>
/// <param name="Status"><c>Pending</c>, <c>Sent</c>, <c>Reviewed</c> or <c>Cancelled</c> (required).</param>
/// <param name="RelatedRecordId">Appointment or exam that created it (optional).</param>
public record SaveReminderResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? OlderAdultId,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(ReminderType.Appointment), nameof(ReminderType.Medication), nameof(ReminderType.Therapy),
        nameof(ReminderType.ExamResult), nameof(ReminderType.Other), ErrorMessage = "InvalidReminderType")]
    string Type,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(PlanningLimits.MessageMaxLength, ErrorMessage = "ReminderMessageLength")]
    string Message,
    [Required(ErrorMessage = "RequiredField")]
    DateTime? ScheduledAt,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(ReminderStatus.Pending), nameof(ReminderStatus.Sent), nameof(ReminderStatus.Reviewed),
        nameof(ReminderStatus.Cancelled), ErrorMessage = "InvalidReminderStatus")]
    string Status,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? RelatedRecordId = null);
