using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Queries;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.AssetManagement.Application.Services;

/// <summary>
///     Query service of the <see cref="ExamEvidence" /> aggregate.
/// </summary>
public interface IExamEvidenceQueryService
{
    /// <summary>
    ///     Lists every record (administrators only).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records or the error.</returns>
    Task<Result<IReadOnlyList<ExamEvidence>, AssetManagementQueryError>> Handle(GetAllExamEvidencesQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists the evidences of several exams (the ones the requester cannot read are left out).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records or the error.</returns>
    Task<Result<IReadOnlyList<ExamEvidence>, AssetManagementQueryError>> Handle(GetExamEvidencesByExamIdsQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a record by identifier.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The record or the error.</returns>
    Task<Result<ExamEvidence, AssetManagementQueryError>> Handle(GetExamEvidenceByIdQuery query,
        CancellationToken cancellationToken = default);
}
