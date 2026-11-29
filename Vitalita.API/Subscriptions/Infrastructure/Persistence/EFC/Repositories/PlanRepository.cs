using Microsoft.EntityFrameworkCore;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="Plan" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class PlanRepository(AppDbContext context) : BaseRepository<Plan>(context), IPlanRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Plan>> FindAllAsync(bool? active = null, CancellationToken cancellationToken = default)
    {
        var plans = Context.Set<Plan>().AsNoTracking();
        if (active is { } value) plans = plans.Where(plan => plan.Active == value);
        return await plans.OrderBy(plan => plan.Id).ToListAsync(cancellationToken);
    }
}
