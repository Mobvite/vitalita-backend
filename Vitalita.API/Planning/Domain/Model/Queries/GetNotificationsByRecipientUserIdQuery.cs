using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Queries;

/// <summary>
///     Query to list the notifications of a recipient.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="RecipientUserId">IAM user that receives them.</param>
/// <param name="Status">Optional filter by status.</param>
public record GetNotificationsByRecipientUserIdQuery(Requester Requester, int RecipientUserId,
    NotificationStatus? Status);
