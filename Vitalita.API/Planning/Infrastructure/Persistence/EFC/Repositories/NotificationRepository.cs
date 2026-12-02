using Microsoft.EntityFrameworkCore;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Planning.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.Planning.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="Notification" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class NotificationRepository(AppDbContext context)
    : BaseRepository<Notification>(context), INotificationRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Notification>> FindByRecipientUserIdAsync(int recipientUserId,
        NotificationStatus? status = null, CancellationToken cancellationToken = default)
    {
        return await Filtered(status)
            .Where(notification => notification.RecipientUserId == recipientUserId)
            .OrderByDescending(notification => notification.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Notification>> FindAllAsync(NotificationStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(status).OrderByDescending(notification => notification.Id)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<Notification> Filtered(NotificationStatus? status)
    {
        var notifications = Context.Set<Notification>().AsQueryable();
        return status is { } value ? notifications.Where(notification => notification.Status == value) : notifications;
    }
}
