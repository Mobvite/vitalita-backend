using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.AssetManagement.Application.Services;

/// <summary>
///     Command service of the <see cref="ExamEvidence" /> aggregate.
/// </summary>
public interface IExamEvidenceCommandService
{
    /// <summary>
    ///     Links a stored file to a medical exam.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created record or the error.</returns>
    Task<Result<ExamEvidence, ExamEvidenceCommandError>> Handle(CreateExamEvidenceCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces the description of an evidence.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated record or the error.</returns>
    Task<Result<ExamEvidence, ExamEvidenceCommandError>> Handle(UpdateExamEvidenceCommand command,
        CancellationToken cancellationToken = default);
}
