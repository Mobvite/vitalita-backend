using Vitalita.API.Shared.Domain.Repositories;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;

namespace Vitalita.API.Subscriptions.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="Subscription" /> aggregate.
/// </summary>
public interface ISubscriptionRepository : IBaseRepository<Subscription>
{
    /// <summary>
    ///     Lists the subscriptions of a user.
    /// </summary>
    /// <param name="userId">Owner user.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The subscriptions, ordered by identifier (the latest is the last one).</returns>
    Task<IReadOnlyList<Subscription>> FindByUserIdAsync(int userId, CancellationToken cancellationToken = default);
}
