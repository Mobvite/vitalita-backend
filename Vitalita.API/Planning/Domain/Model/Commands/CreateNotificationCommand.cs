using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Commands;

/// <summary>
///     Command to send a notification to a user with access to an older adult.
/// </summary>
/// <param name="Requester">The authenticated user (the caregiver in charge).</param>
/// <param name="RecipientUserId">IAM user that receives it.</param>
/// <param name="OlderAdultId">Older adult related.</param>
/// <param name="Type">Type of the notification.</param>
/// <param name="Title">Short title.</param>
/// <param name="Message">Detail.</param>
public record CreateNotificationCommand(
    Requester Requester,
    int RecipientUserId,
    int OlderAdultId,
    NotificationType Type,
    string Title,
    string Message);
