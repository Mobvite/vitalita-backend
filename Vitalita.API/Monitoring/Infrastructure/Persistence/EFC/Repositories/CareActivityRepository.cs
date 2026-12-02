using Microsoft.EntityFrameworkCore;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.Monitoring.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="CareActivity" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class CareActivityRepository(AppDbContext context)
    : BaseRepository<CareActivity>(context), ICareActivityRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CareActivity>> FindByOlderAdultIdAsync(int olderAdultId,
        CareActivityType? activityType = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(activityType)
            .Where(activity => activity.OlderAdultId == olderAdultId)
            .OrderBy(activity => activity.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CareActivity>> FindAllAsync(CareActivityType? activityType = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(activityType).OrderBy(activity => activity.Id).ToListAsync(cancellationToken);
    }

    private IQueryable<CareActivity> Filtered(CareActivityType? activityType)
    {
        var records = Context.Set<CareActivity>().AsQueryable();
        if (activityType is { } activityTypeValue) records = records.Where(activity => activity.ActivityType == activityTypeValue);
        return records;
    }
}
