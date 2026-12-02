using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Commands;

/// <summary>
///     Command of the recipient to change the status of a notification (only to mark it as read).
/// </summary>
/// <param name="Id">Notification identifier.</param>
/// <param name="Requester">The authenticated user (the recipient).</param>
/// <param name="Status">The status sent by the client.</param>
public record UpdateNotificationStatusCommand(int Id, Requester Requester, NotificationStatus Status);
