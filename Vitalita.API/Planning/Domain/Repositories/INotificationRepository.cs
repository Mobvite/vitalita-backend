using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.Planning.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="Notification" /> aggregate.
/// </summary>
public interface INotificationRepository : IBaseRepository<Notification>
{
    /// <summary>
    ///     Lists the notifications of a recipient.
    /// </summary>
    /// <param name="recipientUserId">IAM user that receives them.</param>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The notifications, newest first.</returns>
    Task<IReadOnlyList<Notification>> FindByRecipientUserIdAsync(int recipientUserId,
        NotificationStatus? status = null, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every notification.
    /// </summary>
    /// <param name="status">Optional filter by status.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The notifications, newest first.</returns>
    Task<IReadOnlyList<Notification>> FindAllAsync(NotificationStatus? status = null,
        CancellationToken cancellationToken = default);
}
