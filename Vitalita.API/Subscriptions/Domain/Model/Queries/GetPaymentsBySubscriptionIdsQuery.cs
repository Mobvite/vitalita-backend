using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Queries;

/// <summary>
///     Query to list the payments of one or more subscriptions of the requester.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="SubscriptionIds">Subscriptions to read; empty means every subscription of the requester.</param>
public record GetPaymentsBySubscriptionIdsQuery(Requester Requester, IReadOnlyList<int> SubscriptionIds);
