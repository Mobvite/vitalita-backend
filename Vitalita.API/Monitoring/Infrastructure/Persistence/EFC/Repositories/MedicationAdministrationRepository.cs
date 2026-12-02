using Microsoft.EntityFrameworkCore;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.Monitoring.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="MedicationAdministration" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class MedicationAdministrationRepository(AppDbContext context)
    : BaseRepository<MedicationAdministration>(context), IMedicationAdministrationRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<MedicationAdministration>> FindByOlderAdultIdAsync(int olderAdultId,
        int? medicationId = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(medicationId)
            .Where(administration => administration.OlderAdultId == olderAdultId)
            .OrderBy(administration => administration.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MedicationAdministration>> FindAllAsync(int? medicationId = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(medicationId).OrderBy(administration => administration.Id).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MedicationAdministration>> FindDosesAsync(int medicationId, string scheduledTime,
        DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        return await Context.Set<MedicationAdministration>()
            .Where(administration => administration.MedicationId == medicationId &&
                                     administration.ScheduledTime == scheduledTime &&
                                     administration.AdministeredAt >= fromUtc &&
                                     administration.AdministeredAt < toUtc)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<MedicationAdministration> Filtered(int? medicationId)
    {
        var records = Context.Set<MedicationAdministration>().AsQueryable();
        if (medicationId is { } medicationIdValue) records = records.Where(administration => administration.MedicationId == medicationIdValue);
        return records;
    }
}
