using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Commands;

/// <summary>
///     Command to subscribe the requester to a plan.
/// </summary>
/// <param name="Requester">The authenticated user (the owner).</param>
/// <param name="UserId">User sent by the client; when present it must be the requester.</param>
/// <param name="PlanId">The plan to contract.</param>
public record CreateSubscriptionCommand(Requester Requester, int? UserId, int PlanId);
