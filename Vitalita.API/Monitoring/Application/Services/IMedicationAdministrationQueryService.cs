using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Queries;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Services;

/// <summary>
///     Query service of the <see cref="MedicationAdministration" /> aggregate.
/// </summary>
public interface IMedicationAdministrationQueryService
{
    /// <summary>
    ///     Lists every record (administrators only).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records or the error.</returns>
    Task<Result<IReadOnlyList<MedicationAdministration>,
        MonitoringQueryError>> Handle(GetAllMedicationAdministrationsQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists the records of an older adult.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records or the error.</returns>
    Task<Result<IReadOnlyList<MedicationAdministration>,
        MonitoringQueryError>> Handle(GetMedicationAdministrationsByOlderAdultIdQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a record by identifier.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The record or the error.</returns>
    Task<Result<MedicationAdministration, MonitoringQueryError>> Handle(GetMedicationAdministrationByIdQuery query,
        CancellationToken cancellationToken = default);
}
