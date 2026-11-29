using Vitalita.API.Shared.Domain.Repositories;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;

namespace Vitalita.API.Subscriptions.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="Payment" /> aggregate.
/// </summary>
public interface IPaymentRepository : IBaseRepository<Payment>
{
    /// <summary>
    ///     Lists the payments of several subscriptions.
    /// </summary>
    /// <param name="subscriptionIds">Subscription identifiers.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The payments, newest first.</returns>
    Task<IReadOnlyList<Payment>> FindBySubscriptionIdsAsync(IReadOnlyCollection<int> subscriptionIds,
        CancellationToken cancellationToken = default);
}
