using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.AssetManagement.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="EmergencyReport" /> aggregate.
/// </summary>
public interface IEmergencyReportRepository : IBaseRepository<EmergencyReport>
{
    /// <summary>
    ///     Lists the emergency reports of an older adult.
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The reports, newest first.</returns>
    Task<IReadOnlyList<EmergencyReport>> FindByOlderAdultIdAsync(int olderAdultId,
        EmergencyReportStatus? status = null, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every emergency report.
    /// </summary>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The reports, newest first.</returns>
    Task<IReadOnlyList<EmergencyReport>> FindAllAsync(EmergencyReportStatus? status = null,
        CancellationToken cancellationToken = default);
}
