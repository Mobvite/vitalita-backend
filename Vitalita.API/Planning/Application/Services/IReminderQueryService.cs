using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Queries;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Planning.Application.Services;

/// <summary>
///     Query service of the <see cref="Reminder" /> aggregate.
/// </summary>
public interface IReminderQueryService
{
    /// <summary>
    ///     Lists every reminder (administrators only).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The reminders or the error.</returns>
    Task<Result<IReadOnlyList<Reminder>, PlanningQueryError>> Handle(GetAllRemindersQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists the reminders of an older adult.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The reminders or the error.</returns>
    Task<Result<IReadOnlyList<Reminder>, PlanningQueryError>> Handle(GetRemindersByOlderAdultIdQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a reminder by identifier.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The reminder or the error.</returns>
    Task<Result<Reminder, PlanningQueryError>> Handle(GetReminderByIdQuery query,
        CancellationToken cancellationToken = default);
}
