using Microsoft.EntityFrameworkCore;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="Payment" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class PaymentRepository(AppDbContext context) : BaseRepository<Payment>(context), IPaymentRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Payment>> FindBySubscriptionIdsAsync(IReadOnlyCollection<int> subscriptionIds,
        CancellationToken cancellationToken = default)
    {
        var ids = subscriptionIds.ToList();
        return await Context.Set<Payment>()
            .AsNoTracking()
            .Where(payment => ids.Contains(payment.SubscriptionId))
            .OrderByDescending(payment => payment.PaidAt)
            .ThenByDescending(payment => payment.Id)
            .ToListAsync(cancellationToken);
    }
}
