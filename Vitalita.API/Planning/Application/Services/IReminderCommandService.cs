using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Planning.Application.Services;

/// <summary>
///     Command service of the <see cref="Reminder" /> aggregate.
/// </summary>
public interface IReminderCommandService
{
    /// <summary>
    ///     Creates a reminder.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created reminder or the error.</returns>
    Task<Result<Reminder, ReminderCommandError>> Handle(CreateReminderCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces a reminder (also to review, cancel or reschedule it).
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated reminder or the error.</returns>
    Task<Result<Reminder, ReminderCommandError>> Handle(UpdateReminderCommand command,
        CancellationToken cancellationToken = default);
}
