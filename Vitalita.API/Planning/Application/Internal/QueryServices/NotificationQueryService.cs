using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Planning.Application.Services;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Queries;
using Vitalita.API.Planning.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Planning.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="Notification" /> queries.
/// </summary>
/// <remarks>Notifications are personal: only the recipient (or an administrator) reads them.</remarks>
/// <param name="notificationRepository">Notification repository.</param>
public class NotificationQueryService(INotificationRepository notificationRepository) : INotificationQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<Notification>, PlanningQueryError>> Handle(GetAllNotificationsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(PlanningQueryError.Forbidden);
        return ListSuccess(await notificationRepository.FindAllAsync(query.Status, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<Notification>, PlanningQueryError>> Handle(
        GetNotificationsByRecipientUserIdQuery query, CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin && query.Requester.UserId != query.RecipientUserId)
            return ListFailure(PlanningQueryError.Forbidden);
        return ListSuccess(await notificationRepository.FindByRecipientUserIdAsync(query.RecipientUserId,
            query.Status, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<Notification, PlanningQueryError>> Handle(GetNotificationByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var notification = await notificationRepository.FindByIdAsync(query.Id, cancellationToken);
        if (notification is null)
            return new Result<Notification, PlanningQueryError>.Failure(PlanningQueryError.NotFound);
        return query.Requester.IsAdmin || notification.RecipientUserId == query.Requester.UserId
            ? new Result<Notification, PlanningQueryError>.Success(notification)
            : new Result<Notification, PlanningQueryError>.Failure(PlanningQueryError.Forbidden);
    }

    private static Result<IReadOnlyList<Notification>, PlanningQueryError> ListSuccess(
        IReadOnlyList<Notification> records) =>
        new Result<IReadOnlyList<Notification>, PlanningQueryError>.Success(records);

    private static Result<IReadOnlyList<Notification>, PlanningQueryError> ListFailure(PlanningQueryError error) =>
        new Result<IReadOnlyList<Notification>, PlanningQueryError>.Failure(error);
}
