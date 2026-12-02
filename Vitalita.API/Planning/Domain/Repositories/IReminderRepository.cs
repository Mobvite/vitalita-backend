using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.Planning.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="Reminder" /> aggregate.
/// </summary>
public interface IReminderRepository : IBaseRepository<Reminder>
{
    /// <summary>
    ///     Lists the reminders of an older adult.
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="type">Optional filter by type.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The reminders, ordered by scheduled instant and identifier.</returns>
    Task<IReadOnlyList<Reminder>> FindByOlderAdultIdAsync(int olderAdultId, ReminderStatus? status = null,
        ReminderType? type = null, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every reminder.
    /// </summary>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="type">Optional filter by type.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The reminders, ordered by scheduled instant and identifier.</returns>
    Task<IReadOnlyList<Reminder>> FindAllAsync(ReminderStatus? status = null, ReminderType? type = null,
        CancellationToken cancellationToken = default);
}
