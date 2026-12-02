using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Planning.Application.Internal.Policies;
using Vitalita.API.Planning.Application.Services;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Queries;
using Vitalita.API.Planning.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Planning.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="Reminder" /> queries.
/// </summary>
/// <remarks>
///     Reads need the caregiver in charge or a family member with an active access (administrators read
///     everything). An older adult the requester cannot read, or that does not exist, is <c>Forbidden</c>.
/// </remarks>
/// <param name="reminderRepository">Reminder repository.</param>
/// <param name="accessPolicy">Access rules for the planning data of an older adult.</param>
public class ReminderQueryService(IReminderRepository reminderRepository, PlanningAccessPolicy accessPolicy)
    : IReminderQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<Reminder>, PlanningQueryError>> Handle(GetAllRemindersQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(PlanningQueryError.Forbidden);
        return ListSuccess(await reminderRepository.FindAllAsync(query.Status, query.Type, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<Reminder>, PlanningQueryError>> Handle(
        GetRemindersByOlderAdultIdQuery query, CancellationToken cancellationToken = default)
    {
        if (!await accessPolicy.CanReadAsync(query.Requester, query.OlderAdultId, cancellationToken))
            return ListFailure(PlanningQueryError.Forbidden);
        return ListSuccess(await reminderRepository.FindByOlderAdultIdAsync(query.OlderAdultId, query.Status,
            query.Type, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<Reminder, PlanningQueryError>> Handle(GetReminderByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var reminder = await reminderRepository.FindByIdAsync(query.Id, cancellationToken);
        if (reminder is null) return new Result<Reminder, PlanningQueryError>.Failure(PlanningQueryError.NotFound);
        return await accessPolicy.CanReadAsync(query.Requester, reminder.OlderAdultId, cancellationToken)
            ? new Result<Reminder, PlanningQueryError>.Success(reminder)
            : new Result<Reminder, PlanningQueryError>.Failure(PlanningQueryError.Forbidden);
    }

    private static Result<IReadOnlyList<Reminder>, PlanningQueryError> ListSuccess(IReadOnlyList<Reminder> records) =>
        new Result<IReadOnlyList<Reminder>, PlanningQueryError>.Success(records);

    private static Result<IReadOnlyList<Reminder>, PlanningQueryError> ListFailure(PlanningQueryError error) =>
        new Result<IReadOnlyList<Reminder>, PlanningQueryError>.Failure(error);
}
