using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Queries;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Planning.Application.Services;

/// <summary>
///     Query service of the <see cref="Notification" /> aggregate.
/// </summary>
public interface INotificationQueryService
{
    /// <summary>
    ///     Lists every notification (administrators only).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The notifications or the error.</returns>
    Task<Result<IReadOnlyList<Notification>, PlanningQueryError>> Handle(GetAllNotificationsQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists the notifications of a recipient (the recipient themselves or an administrator).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The notifications or the error.</returns>
    Task<Result<IReadOnlyList<Notification>, PlanningQueryError>> Handle(GetNotificationsByRecipientUserIdQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a notification by identifier (the recipient or an administrator).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The notification or the error.</returns>
    Task<Result<Notification, PlanningQueryError>> Handle(GetNotificationByIdQuery query,
        CancellationToken cancellationToken = default);
}
