using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.Monitoring.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="CareActivity" /> aggregate.
/// </summary>
public interface ICareActivityRepository : IBaseRepository<CareActivity>
{
    /// <summary>
    ///     Lists the care activities of an older adult.
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="activityType">Optional filter by activity type.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records, ordered by identifier.</returns>
    Task<IReadOnlyList<CareActivity>> FindByOlderAdultIdAsync(int olderAdultId, CareActivityType? activityType = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every care activity.
    /// </summary>
    /// <param name="activityType">Optional filter by activity type.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records, ordered by identifier.</returns>
    Task<IReadOnlyList<CareActivity>> FindAllAsync(CareActivityType? activityType = null,
        CancellationToken cancellationToken = default);
}
