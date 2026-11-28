using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Queries;

namespace Vitalita.API.Subscriptions.Application.Services;

/// <summary>
///     Query service of the <see cref="Subscription" /> aggregate. A user only reads their own subscriptions.
/// </summary>
public interface ISubscriptionQueryService
{
    /// <summary>Lists the subscriptions of the requester, or Forbidden for another user.</summary>
    Task<Result<IReadOnlyList<Subscription>, SubscriptionsQueryError>> Handle(GetSubscriptionsByUserIdQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Gets a subscription of the requester: NotFound or Forbidden otherwise.</summary>
    Task<Result<Subscription, SubscriptionsQueryError>> Handle(GetSubscriptionByIdQuery query,
        CancellationToken cancellationToken = default);
}
