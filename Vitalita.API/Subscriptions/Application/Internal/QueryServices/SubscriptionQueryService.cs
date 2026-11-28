using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Services;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Queries;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="Subscription" /> queries.
/// </summary>
/// <remarks>
///     A user only reads their own subscriptions. Subscriptions whose paid period ended are returned as
///     <c>Expired</c> (the stored status is updated by the next command on them).
/// </remarks>
/// <param name="subscriptionRepository">Subscription repository.</param>
/// <param name="clock">Clock.</param>
public class SubscriptionQueryService(ISubscriptionRepository subscriptionRepository, IClock clock)
    : ISubscriptionQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<Subscription>, SubscriptionsQueryError>> Handle(
        GetSubscriptionsByUserIdQuery query, CancellationToken cancellationToken = default)
    {
        var userId = query.UserId ?? query.Requester.UserId;
        if (userId != query.Requester.UserId)
            return new Result<IReadOnlyList<Subscription>, SubscriptionsQueryError>.Failure(
                SubscriptionsQueryError.Forbidden);

        var subscriptions = await subscriptionRepository.FindByUserIdAsync(userId, cancellationToken);
        foreach (var subscription in subscriptions) subscription.ExpireIfDue(clock.UtcNow);
        return new Result<IReadOnlyList<Subscription>, SubscriptionsQueryError>.Success(subscriptions);
    }

    /// <inheritdoc />
    public async Task<Result<Subscription, SubscriptionsQueryError>> Handle(GetSubscriptionByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var subscription = await subscriptionRepository.FindByIdAsync(query.Id, cancellationToken);
        if (subscription is null)
            return new Result<Subscription, SubscriptionsQueryError>.Failure(SubscriptionsQueryError.NotFound);
        if (subscription.UserId != query.Requester.UserId)
            return new Result<Subscription, SubscriptionsQueryError>.Failure(SubscriptionsQueryError.Forbidden);

        subscription.ExpireIfDue(clock.UtcNow);
        return new Result<Subscription, SubscriptionsQueryError>.Success(subscription);
    }
}
