using Microsoft.EntityFrameworkCore;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="Subscription" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class SubscriptionRepository(AppDbContext context)
    : BaseRepository<Subscription>(context), ISubscriptionRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Subscription>> FindByUserIdAsync(int userId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Subscription>()
            .Where(subscription => subscription.UserId == userId)
            .OrderBy(subscription => subscription.Id)
            .ToListAsync(cancellationToken);
    }
}
