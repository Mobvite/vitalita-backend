using Microsoft.EntityFrameworkCore;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Planning.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.Planning.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="Reminder" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class ReminderRepository(AppDbContext context) : BaseRepository<Reminder>(context), IReminderRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Reminder>> FindByOlderAdultIdAsync(int olderAdultId,
        ReminderStatus? status = null, ReminderType? type = null, CancellationToken cancellationToken = default)
    {
        return await Filtered(status, type)
            .Where(reminder => reminder.OlderAdultId == olderAdultId)
            .OrderBy(reminder => reminder.ScheduledAt).ThenBy(reminder => reminder.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Reminder>> FindAllAsync(ReminderStatus? status = null, ReminderType? type = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(status, type)
            .OrderBy(reminder => reminder.ScheduledAt).ThenBy(reminder => reminder.Id)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<Reminder> Filtered(ReminderStatus? status, ReminderType? type)
    {
        var reminders = Context.Set<Reminder>().AsQueryable();
        if (status is { } statusValue) reminders = reminders.Where(reminder => reminder.Status == statusValue);
        if (type is { } typeValue) reminders = reminders.Where(reminder => reminder.Type == typeValue);
        return reminders;
    }
}
