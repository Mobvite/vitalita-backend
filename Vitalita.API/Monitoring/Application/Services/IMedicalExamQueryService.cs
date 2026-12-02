using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Queries;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Services;

/// <summary>
///     Query service of the <see cref="MedicalExam" /> aggregate.
/// </summary>
public interface IMedicalExamQueryService
{
    /// <summary>
    ///     Lists every record (administrators only).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records or the error.</returns>
    Task<Result<IReadOnlyList<MedicalExam>, MonitoringQueryError>> Handle(GetAllMedicalExamsQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists the records of an older adult.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records or the error.</returns>
    Task<Result<IReadOnlyList<MedicalExam>, MonitoringQueryError>> Handle(GetMedicalExamsByOlderAdultIdQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a record by identifier.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The record or the error.</returns>
    Task<Result<MedicalExam, MonitoringQueryError>> Handle(GetMedicalExamByIdQuery query,
        CancellationToken cancellationToken = default);
}
