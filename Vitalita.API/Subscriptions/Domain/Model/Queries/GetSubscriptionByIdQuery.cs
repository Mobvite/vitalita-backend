using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Queries;

/// <summary>
///     Query to get a subscription of the requester.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Subscription identifier.</param>
public record GetSubscriptionByIdQuery(Requester Requester, int Id);
