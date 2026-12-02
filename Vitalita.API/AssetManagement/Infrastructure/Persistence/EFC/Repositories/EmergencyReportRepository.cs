using Microsoft.EntityFrameworkCore;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.AssetManagement.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.AssetManagement.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="EmergencyReport" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class EmergencyReportRepository(AppDbContext context)
    : BaseRepository<EmergencyReport>(context), IEmergencyReportRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<EmergencyReport>> FindByOlderAdultIdAsync(int olderAdultId,
        EmergencyReportStatus? status = null, CancellationToken cancellationToken = default)
    {
        return await Filtered(status).Where(report => report.OlderAdultId == olderAdultId)
            .OrderByDescending(report => report.Id).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<EmergencyReport>> FindAllAsync(EmergencyReportStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(status).OrderByDescending(report => report.Id).ToListAsync(cancellationToken);
    }

    private IQueryable<EmergencyReport> Filtered(EmergencyReportStatus? status)
    {
        var reports = Context.Set<EmergencyReport>().AsQueryable();
        return status is { } value ? reports.Where(report => report.Status == value) : reports;
    }
}
