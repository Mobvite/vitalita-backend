using Vitalita.API.Shared.Domain.Repositories;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;

namespace Vitalita.API.Subscriptions.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="Plan" /> aggregate.
/// </summary>
public interface IPlanRepository : IBaseRepository<Plan>
{
    /// <summary>
    ///     Lists the plans.
    /// </summary>
    /// <param name="active">Optional filter by the active flag.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The plans, ordered by identifier.</returns>
    Task<IReadOnlyList<Plan>> FindAllAsync(bool? active = null, CancellationToken cancellationToken = default);
}
