using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Commands;

/// <summary>
///     Command to change the status of a subscription (only to cancel it).
/// </summary>
/// <param name="Id">Subscription identifier.</param>
/// <param name="Requester">The authenticated user; it must be the owner.</param>
/// <param name="Status">The requested status.</param>
/// <param name="UserId">User sent by the client; when present it must be the current one.</param>
/// <param name="PlanId">Plan sent by the client; when present it must be the current one.</param>
public record UpdateSubscriptionStatusCommand(
    int Id,
    Requester Requester,
    SubscriptionStatus Status,
    int? UserId = null,
    int? PlanId = null);
