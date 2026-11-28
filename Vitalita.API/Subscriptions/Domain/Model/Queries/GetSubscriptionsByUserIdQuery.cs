using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Queries;

/// <summary>
///     Query to list the subscriptions of a user (only the user itself).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="UserId">Owner user; <c>null</c> means the requester.</param>
public record GetSubscriptionsByUserIdQuery(Requester Requester, int? UserId);
