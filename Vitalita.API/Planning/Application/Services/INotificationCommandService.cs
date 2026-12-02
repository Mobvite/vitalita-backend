using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Planning.Application.Services;

/// <summary>
///     Command service of the <see cref="Notification" /> aggregate.
/// </summary>
public interface INotificationCommandService
{
    /// <summary>
    ///     Sends a notification to a user with access to an older adult.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created notification or the error.</returns>
    Task<Result<Notification, NotificationCommandError>> Handle(CreateNotificationCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Changes the status of a notification (the recipient marks it as read).
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated notification or the error.</returns>
    Task<Result<Notification, NotificationCommandError>> Handle(UpdateNotificationStatusCommand command,
        CancellationToken cancellationToken = default);
}
