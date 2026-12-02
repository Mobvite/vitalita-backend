using Microsoft.EntityFrameworkCore;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.Monitoring.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="MedicalExam" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class MedicalExamRepository(AppDbContext context)
    : BaseRepository<MedicalExam>(context), IMedicalExamRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<MedicalExam>> FindByOlderAdultIdAsync(int olderAdultId,
        ExamCategory? category = null, ExamStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(category, status)
            .Where(exam => exam.OlderAdultId == olderAdultId)
            .OrderBy(exam => exam.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MedicalExam>> FindAllAsync(ExamCategory? category = null, ExamStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(category, status).OrderBy(exam => exam.Id).ToListAsync(cancellationToken);
    }

    private IQueryable<MedicalExam> Filtered(ExamCategory? category, ExamStatus? status)
    {
        var records = Context.Set<MedicalExam>().AsQueryable();
        if (category is { } categoryValue) records = records.Where(exam => exam.Category == categoryValue);
        if (status is { } statusValue) records = records.Where(exam => exam.Status == statusValue);
        return records;
    }
}
