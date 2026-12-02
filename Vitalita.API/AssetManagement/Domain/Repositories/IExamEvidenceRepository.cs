using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.AssetManagement.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="ExamEvidence" /> aggregate.
/// </summary>
public interface IExamEvidenceRepository : IBaseRepository<ExamEvidence>
{
    /// <summary>
    ///     Lists the evidences of several exams.
    /// </summary>
    /// <param name="examIds">Medical exam identifiers.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The evidences, ordered by identifier.</returns>
    Task<IReadOnlyList<ExamEvidence>> FindByExamIdsAsync(IReadOnlyCollection<int> examIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every evidence.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The evidences, ordered by identifier.</returns>
    Task<IReadOnlyList<ExamEvidence>> FindAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Checks whether a file is already linked to an exam.
    /// </summary>
    /// <param name="examId">Medical exam identifier.</param>
    /// <param name="assetId">Clinical asset identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns><c>true</c> when the pair exists.</returns>
    Task<bool> ExistsByExamIdAndAssetIdAsync(int examId, int assetId, CancellationToken cancellationToken = default);
}
