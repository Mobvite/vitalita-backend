using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.Monitoring.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="MedicationAdministration" /> aggregate.
/// </summary>
public interface IMedicationAdministrationRepository : IBaseRepository<MedicationAdministration>
{
    /// <summary>
    ///     Lists the medication administrations of an older adult.
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="medicationId">Optional filter by medication.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records, ordered by identifier.</returns>
    Task<IReadOnlyList<MedicationAdministration>> FindByOlderAdultIdAsync(int olderAdultId, int? medicationId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every medication administration.
    /// </summary>
    /// <param name="medicationId">Optional filter by medication.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records, ordered by identifier.</returns>
    Task<IReadOnlyList<MedicationAdministration>> FindAllAsync(int? medicationId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Finds the administrations of a medication and scheduled time recorded inside a UTC range, used to detect
    ///     a duplicated dose.
    /// </summary>
    /// <param name="medicationId">Medication identifier.</param>
    /// <param name="scheduledTime">Scheduled time <c>HH:mm</c>.</param>
    /// <param name="fromUtc">Start of the range (inclusive).</param>
    /// <param name="toUtc">End of the range (exclusive).</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The matching administrations.</returns>
    Task<IReadOnlyList<MedicationAdministration>> FindDosesAsync(int medicationId, string scheduledTime,
        DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);
}
