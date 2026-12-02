using Vitalita.API.Planning.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Interfaces.REST.Resources;

/// <summary>
///     Notification of a user about an older adult.
/// </summary>
/// <param name="Id">Notification identifier.</param>
/// <param name="RecipientUserId">IAM user that receives it.</param>
/// <param name="OlderAdultId">Older adult related.</param>
/// <param name="Type">Type of the notification.</param>
/// <param name="Title">Short title.</param>
/// <param name="Message">Detail.</param>
/// <param name="Status">State of the notification.</param>
/// <param name="CreatedAt">UTC instant when it was created (set by the server).</param>
/// <param name="ReadAt">UTC instant when it was read (<c>null</c> until then; set by the server).</param>
public record NotificationResource(
    int Id,
    int RecipientUserId,
    int OlderAdultId,
    NotificationType Type,
    string Title,
    string Message,
    NotificationStatus Status,
    DateTime? CreatedAt,
    DateTime? ReadAt);
