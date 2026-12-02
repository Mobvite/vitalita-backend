using Microsoft.EntityFrameworkCore;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.AssetManagement.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="ExamEvidence" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class ExamEvidenceRepository(AppDbContext context)
    : BaseRepository<ExamEvidence>(context), IExamEvidenceRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ExamEvidence>> FindByExamIdsAsync(IReadOnlyCollection<int> examIds,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<ExamEvidence>().Where(evidence => examIds.Contains(evidence.ExamId))
            .OrderBy(evidence => evidence.Id).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ExamEvidence>> FindAllAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<ExamEvidence>().OrderBy(evidence => evidence.Id).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsByExamIdAndAssetIdAsync(int examId, int assetId,
        CancellationToken cancellationToken = default) =>
        Context.Set<ExamEvidence>()
            .AnyAsync(evidence => evidence.ExamId == examId && evidence.AssetId == assetId, cancellationToken);
}
