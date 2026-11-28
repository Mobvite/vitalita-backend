using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Queries;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="Payment" /> queries.
/// </summary>
/// <remarks>
///     A user only reads the payments of their own subscriptions. A filter with a subscription of another user (or
///     one that does not exist) is <c>Forbidden</c>, so identifiers of other users cannot be discovered.
/// </remarks>
/// <param name="paymentRepository">Payment repository.</param>
/// <param name="subscriptionRepository">Subscription repository.</param>
public class PaymentQueryService(IPaymentRepository paymentRepository, ISubscriptionRepository subscriptionRepository)
    : IPaymentQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<Payment>, SubscriptionsQueryError>> Handle(
        GetPaymentsBySubscriptionIdsQuery query, CancellationToken cancellationToken = default)
    {
        var owned = (await subscriptionRepository.FindByUserIdAsync(query.Requester.UserId, cancellationToken))
            .Select(subscription => subscription.Id)
            .ToHashSet();
        var requested = query.SubscriptionIds.Count == 0 ? owned : query.SubscriptionIds.ToHashSet();
        if (!requested.IsSubsetOf(owned))
            return new Result<IReadOnlyList<Payment>, SubscriptionsQueryError>.Failure(SubscriptionsQueryError.Forbidden);

        IReadOnlyList<Payment> payments = requested.Count == 0
            ? []
            : await paymentRepository.FindBySubscriptionIdsAsync(requested, cancellationToken);
        return new Result<IReadOnlyList<Payment>, SubscriptionsQueryError>.Success(payments);
    }

    /// <inheritdoc />
    public async Task<Result<Payment, SubscriptionsQueryError>> Handle(GetPaymentByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var payment = await paymentRepository.FindByIdAsync(query.Id, cancellationToken);
        if (payment is null) return new Result<Payment, SubscriptionsQueryError>.Failure(SubscriptionsQueryError.NotFound);

        var subscription = await subscriptionRepository.FindByIdAsync(payment.SubscriptionId, cancellationToken);
        return subscription?.UserId == query.Requester.UserId
            ? new Result<Payment, SubscriptionsQueryError>.Success(payment)
            : new Result<Payment, SubscriptionsQueryError>.Failure(SubscriptionsQueryError.Forbidden);
    }
}
