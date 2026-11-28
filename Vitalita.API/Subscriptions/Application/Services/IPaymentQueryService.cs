using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Queries;

namespace Vitalita.API.Subscriptions.Application.Services;

/// <summary>
///     Query service of the <see cref="Payment" /> aggregate. A user only reads the payments of their subscriptions.
/// </summary>
public interface IPaymentQueryService
{
    /// <summary>Lists the payments of subscriptions of the requester, or Forbidden when one belongs to another user.</summary>
    Task<Result<IReadOnlyList<Payment>, SubscriptionsQueryError>> Handle(GetPaymentsBySubscriptionIdsQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>Gets a payment of the requester: NotFound or Forbidden otherwise.</summary>
    Task<Result<Payment, SubscriptionsQueryError>> Handle(GetPaymentByIdQuery query,
        CancellationToken cancellationToken = default);
}
