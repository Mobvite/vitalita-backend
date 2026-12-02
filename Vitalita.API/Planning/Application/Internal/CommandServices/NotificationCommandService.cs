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
///     Application service that handles the <see cref="Notification" /> commands (US24).
/// </summary>
/// <remarks>
///     The caregiver in charge (or an administrator) sends notifications about an older adult, only to users with
///     access to it (the caregiver or a family member with an active access). Only the recipient changes a
///     notification, and only to mark it as read.
/// </remarks>
/// <param name="notificationRepository">Notification repository.</param>
/// <param name="accessPolicy">Access rules for the planning data of an older adult.</param>
/// <param name="clock">Clock.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class NotificationCommandService(
    INotificationRepository notificationRepository,
    PlanningAccessPolicy accessPolicy,
    IClock clock,
    IUnitOfWork unitOfWork,
    ILogger<NotificationCommandService> logger)
    : INotificationCommandService
{
    /// <inheritdoc />
    public async Task<Result<Notification, NotificationCommandError>> Handle(CreateNotificationCommand command,
        CancellationToken cancellationToken = default)
    {
        switch (await accessPolicy.CheckNewRecordAsync(command.Requester, command.OlderAdultId, cancellationToken))
        {
            case NewPlanningRecordAccess.Forbidden: return Fail(NotificationCommandError.Forbidden);
            case NewPlanningRecordAccess.OlderAdultNotFound: return Fail(NotificationCommandError.OlderAdultNotFound);
        }

        if (!await accessPolicy.CanReceiveAsync(command.RecipientUserId, command.OlderAdultId, cancellationToken))
            return Fail(NotificationCommandError.RecipientWithoutAccess);

        var notification = new Notification(command.RecipientUserId, command.OlderAdultId, command.Type,
            command.Title, command.Message, clock.UtcNow);
        try
        {
            await notificationRepository.AddAsync(notification, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Notification {NotificationId} sent to user {RecipientUserId}", notification.Id,
                notification.RecipientUserId);
            return new Result<Notification, NotificationCommandError>.Success(notification);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while creating a notification");
            return Fail(NotificationCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<Notification, NotificationCommandError>> Handle(UpdateNotificationStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        var notification = await notificationRepository.FindByIdAsync(command.Id, cancellationToken);
        if (notification is null) return Fail(NotificationCommandError.NotFound);
        if (!command.Requester.IsAdmin && notification.RecipientUserId != command.Requester.UserId)
            return Fail(NotificationCommandError.Forbidden);

        try
        {
            notification.ChangeStatus(command.Status, clock.UtcNow);
        }
        catch (NotificationStatusChangeNotAllowedException)
        {
            return Fail(NotificationCommandError.StatusChangeNotAllowed);
        }

        try
        {
            notificationRepository.Update(notification);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<Notification, NotificationCommandError>.Success(notification);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating notification {NotificationId}", command.Id);
            return Fail(NotificationCommandError.UnexpectedError);
        }
    }

    private static Result<Notification, NotificationCommandError> Fail(NotificationCommandError error) =>
        new Result<Notification, NotificationCommandError>.Failure(error);
}
