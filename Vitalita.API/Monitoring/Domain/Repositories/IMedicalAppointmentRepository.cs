using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.Monitoring.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="MedicalAppointment" /> aggregate.
/// </summary>
public interface IMedicalAppointmentRepository : IBaseRepository<MedicalAppointment>
{
    /// <summary>
    ///     Lists the medical appointments of an older adult.
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records, ordered by identifier.</returns>
    Task<IReadOnlyList<MedicalAppointment>> FindByOlderAdultIdAsync(int olderAdultId, AppointmentStatus? status = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every medical appointment.
    /// </summary>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records, ordered by identifier.</returns>
    Task<IReadOnlyList<MedicalAppointment>> FindAllAsync(AppointmentStatus? status = null,
        CancellationToken cancellationToken = default);
}
