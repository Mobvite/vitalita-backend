using Microsoft.EntityFrameworkCore;
using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Planning.Application.Internal.Policies;
using Vitalita.API.Planning.Application.Services;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Commands;
using Vitalita.API.Planning.Domain.Model.Exceptions;
using Vitalita.API.Planning.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Repositories;
using Vitalita.API.Shared.Domain.Services;

namespace Vitalita.API.Planning.Application.Internal.CommandServices;

/// <summary>
///     Application service that handles the <see cref="Reminder" /> commands (US25, US34).
/// </summary>
/// <remarks>
///     Only the caregiver in charge (or an administrator) creates and edits reminders; the author comes from the
///     token. The automatic reminders of appointments and exams are created by the client (policy of US25), so the
///     API stores them like any other reminder.
/// </remarks>
/// <param name="reminderRepository">Reminder repository.</param>
/// <param name="accessPolicy">Access rules for the planning data of an older adult.</param>
/// <param name="clock">Clock.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class ReminderCommandService(
    IReminderRepository reminderRepository,
    PlanningAccessPolicy accessPolicy,
    IClock clock,
    IUnitOfWork unitOfWork,
    ILogger<ReminderCommandService> logger)
    : IReminderCommandService
{
    /// <inheritdoc />
    public async Task<Result<Reminder, ReminderCommandError>> Handle(CreateReminderCommand command,
        CancellationToken cancellationToken = default)
    {
        switch (await accessPolicy.CheckNewRecordAsync(command.Requester, command.OlderAdultId, cancellationToken))
        {
            case NewPlanningRecordAccess.Forbidden: return Fail(ReminderCommandError.Forbidden);
            case NewPlanningRecordAccess.OlderAdultNotFound: return Fail(ReminderCommandError.OlderAdultNotFound);
        }

        Reminder reminder;
        try
        {
            reminder = new Reminder(command.OlderAdultId, command.Requester.UserId, command.Data, clock.UtcNow);
        }
        catch (InvalidNewReminderStatusException)
        {
            return Fail(ReminderCommandError.InvalidNewStatus);
        }
        catch (ScheduledAtInPastException)
        {
            return Fail(ReminderCommandError.ScheduledAtInPast);
        }

        try
        {
            await reminderRepository.AddAsync(reminder, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Reminder {ReminderId} created for older adult {OlderAdultId}", reminder.Id,
                reminder.OlderAdultId);
            return new Result<Reminder, ReminderCommandError>.Success(reminder);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while creating a reminder");
            return Fail(ReminderCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<Reminder, ReminderCommandError>> Handle(UpdateReminderCommand command,
        CancellationToken cancellationToken = default)
    {
        var reminder = await reminderRepository.FindByIdAsync(command.Id, cancellationToken);
        if (reminder is null) return Fail(ReminderCommandError.NotFound);
        if (!await accessPolicy.CanWriteAsync(command.Requester, reminder.OlderAdultId, cancellationToken))
            return Fail(ReminderCommandError.Forbidden);

        try
        {
            reminder.Update(command.OlderAdultId, command.Data, clock.UtcNow);
        }
        catch (OlderAdultChangeNotAllowedException)
        {
            return Fail(ReminderCommandError.OlderAdultChangeNotAllowed);
        }
        catch (ReminderStatusTransitionNotAllowedException)
        {
            return Fail(ReminderCommandError.StatusTransitionNotAllowed);
        }
        catch (ScheduledAtInPastException)
        {
            return Fail(ReminderCommandError.ScheduledAtInPast);
        }

        try
        {
            reminderRepository.Update(reminder);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<Reminder, ReminderCommandError>.Success(reminder);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating reminder {ReminderId}", command.Id);
            return Fail(ReminderCommandError.UnexpectedError);
        }
    }

    private static Result<Reminder, ReminderCommandError> Fail(ReminderCommandError error) =>
        new Result<Reminder, ReminderCommandError>.Failure(error);
}
