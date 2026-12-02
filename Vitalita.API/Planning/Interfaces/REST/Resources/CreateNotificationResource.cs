using System.ComponentModel.DataAnnotations;
using Vitalita.API.Planning.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST /notifications</c>. <c>id</c>, <c>status</c>, <c>createdAt</c> and <c>readAt</c> sent by the
///     client are ignored: a new notification is <c>Sent</c> and its instants are set by the server.
/// </summary>
/// <param name="RecipientUserId">IAM user that receives it; it must have access to the older adult (required).</param>
/// <param name="OlderAdultId">Older adult related (required).</param>
/// <param name="Type"><c>HealthUpdate</c>, <c>AppointmentUpdate</c>, <c>ExamUpdate</c>, <c>Emergency</c> or <c>Invitation</c> (required).</param>
/// <param name="Title">Short title (required, up to 100 characters).</param>
/// <param name="Message">Detail (required, up to 500 characters).</param>
public record CreateNotificationResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? RecipientUserId,
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? OlderAdultId,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(NotificationType.HealthUpdate), nameof(NotificationType.AppointmentUpdate),
        nameof(NotificationType.ExamUpdate), nameof(NotificationType.Emergency), nameof(NotificationType.Invitation),
        ErrorMessage = "InvalidNotificationType")]
    string Type,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(PlanningLimits.TitleMaxLength, ErrorMessage = "NotificationTitleLength")]
    string Title,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(PlanningLimits.MessageMaxLength, ErrorMessage = "NotificationMessageLength")]
    string Message);
