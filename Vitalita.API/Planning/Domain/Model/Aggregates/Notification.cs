using Vitalita.API.Planning.Domain.Model.Exceptions;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model;

namespace Vitalita.API.Planning.Domain.Model.Aggregates;

/// <summary>
///     Notification aggregate root: tells a user about a relevant update of an older adult (US24).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>A new notification is <see cref="NotificationStatus.Sent" />; <see cref="CreatedAt" /> is the server instant.</description></item>
///         <item><description>The recipient can only mark it as read; <see cref="ReadAt" /> is set by the server and Read is final.</description></item>
///         <item><description>The content never changes and there is no delete.</description></item>
///     </list>
/// </remarks>
public class Notification : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected Notification()
    {
        Title = Message = string.Empty;
    }

    /// <summary>
    ///     Creates a notification for a recipient.
    /// </summary>
    /// <param name="recipientUserId">IAM user that receives it.</param>
    /// <param name="olderAdultId">Older adult related.</param>
    /// <param name="type">Type of the notification.</param>
    /// <param name="title">Short title (required).</param>
    /// <param name="message">Detail (required).</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an identifier is not positive.</exception>
    /// <exception cref="ArgumentException">Thrown when the title or the message is empty.</exception>
    public Notification(int recipientUserId, int olderAdultId, NotificationType type, string title, string message,
        DateTime utcNow) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(recipientUserId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        RecipientUserId = recipientUserId;
        OlderAdultId = olderAdultId;
        Type = type;
        Title = title.Trim();
        Message = message.Trim();
        Status = NotificationStatus.Sent;
        CreatedAt = utcNow;
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the IAM user that receives the notification.</summary>
    public int RecipientUserId { get; private set; }

    /// <summary>Gets the older adult related.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the type of the notification.</summary>
    public NotificationType Type { get; private set; }

    /// <summary>Gets the short title.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the detail.</summary>
    public string Message { get; private set; }

    /// <summary>Gets the state of the notification.</summary>
    public NotificationStatus Status { get; private set; }

    /// <summary>Gets the UTC instant when the recipient read it (set by the server).</summary>
    public DateTime? ReadAt { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Applies the status sent by the recipient: the same status changes nothing and Read marks it as read.
    /// </summary>
    /// <param name="status">The status sent by the client.</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="NotificationStatusChangeNotAllowedException">Thrown for any other status change.</exception>
    public void ChangeStatus(NotificationStatus status, DateTime utcNow)
    {
        if (status == Status) return;
        if (status != NotificationStatus.Read) throw new NotificationStatusChangeNotAllowedException();
        Status = NotificationStatus.Read;
        ReadAt = utcNow;
    }
}
