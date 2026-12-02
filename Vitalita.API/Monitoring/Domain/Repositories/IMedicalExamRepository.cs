using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.Monitoring.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="MedicalExam" /> aggregate.
/// </summary>
public interface IMedicalExamRepository : IBaseRepository<MedicalExam>
{
    /// <summary>
    ///     Lists the medical exams of an older adult.
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="category">Optional filter by category.</param>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records, ordered by identifier.</returns>
    Task<IReadOnlyList<MedicalExam>> FindByOlderAdultIdAsync(int olderAdultId, ExamCategory? category = null,
        ExamStatus? status = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every medical exam.
    /// </summary>
    /// <param name="category">Optional filter by category.</param>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records, ordered by identifier.</returns>
    Task<IReadOnlyList<MedicalExam>> FindAllAsync(ExamCategory? category = null, ExamStatus? status = null,
        CancellationToken cancellationToken = default);
}
