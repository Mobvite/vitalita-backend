using Vitalita.API.Planning.Domain.Model.Exceptions;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model;

namespace Vitalita.API.Planning.Domain.Model.Aggregates;

/// <summary>
///     Reminder aggregate root: warns the caregiver about a pending activity of an older adult (US25, US34).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description><see cref="UserId" /> is the caregiver that created it (from the token) and never changes.</description></item>
///         <item><description>A new reminder is Pending or Sent and its instant cannot be in the past (5 minutes of clock skew).</description></item>
///         <item><description>On update the instant is checked again only when it changes (1 second of tolerance), so an overdue reminder can still be reviewed or cancelled.</description></item>
///         <item><description>Reviewed and Cancelled are final. <see cref="ReviewedAt" /> is set by the server.</description></item>
///         <item><description>There is no delete (a reminder is cancelled) and the older adult never changes.</description></item>
///     </list>
/// </remarks>
public class Reminder : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected Reminder()
    {
        Message = string.Empty;
    }

    /// <summary>
    ///     Creates a reminder.
    /// </summary>
    /// <param name="olderAdultId">Older adult of the reminder.</param>
    /// <param name="userId">IAM user that creates and receives it.</param>
    /// <param name="data">The reminder data.</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an identifier is not positive.</exception>
    /// <exception cref="ArgumentException">Thrown when the message is empty.</exception>
    /// <exception cref="InvalidNewReminderStatusException">Thrown when the status is Reviewed or Cancelled.</exception>
    /// <exception cref="ScheduledAtInPastException">Thrown when the instant is in the past.</exception>
    public Reminder(int olderAdultId, int userId, ReminderData data, DateTime utcNow) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        ArgumentNullException.ThrowIfNull(data);
        if (data.Status is not (ReminderStatus.Pending or ReminderStatus.Sent))
            throw new InvalidNewReminderStatusException();
        var scheduledAt = AsUtc(data.ScheduledAt);
        if (scheduledAt < utcNow - PlanningLimits.MaxClockSkew) throw new ScheduledAtInPastException();
        OlderAdultId = olderAdultId;
        UserId = userId;
        SetData(data, scheduledAt, utcNow);
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the older adult of the reminder.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the IAM user that created and receives the reminder.</summary>
    public int UserId { get; private set; }

    /// <summary>Gets the appointment or exam that created it (<c>null</c> for a personal reminder).</summary>
    public int? RelatedRecordId { get; private set; }

    /// <summary>Gets the type of the reminder.</summary>
    public ReminderType Type { get; private set; }

    /// <summary>Gets the text of the reminder.</summary>
    public string Message { get; private set; }

    /// <summary>Gets the UTC instant when the reminder must be shown.</summary>
    public DateTime ScheduledAt { get; private set; }

    /// <summary>Gets the state of the reminder.</summary>
    public ReminderStatus Status { get; private set; }

    /// <summary>Gets the UTC instant when the caregiver reviewed it (set by the server).</summary>
    public DateTime? ReviewedAt { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Replaces the reminder data (also to review, cancel or reschedule it). The author is kept.
    /// </summary>
    /// <param name="olderAdultId">The older adult sent by the client; it must be the current one.</param>
    /// <param name="data">The new data.</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="OlderAdultChangeNotAllowedException">Thrown when the older adult is another one.</exception>
    /// <exception cref="ReminderStatusTransitionNotAllowedException">Thrown when a final status changes.</exception>
    /// <exception cref="ScheduledAtInPastException">Thrown when the instant changes to the past.</exception>
    public void Update(int olderAdultId, ReminderData data, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (olderAdultId != OlderAdultId) throw new OlderAdultChangeNotAllowedException();
        if (Status is ReminderStatus.Reviewed or ReminderStatus.Cancelled && data.Status != Status)
            throw new ReminderStatusTransitionNotAllowedException();
        var scheduledAt = AsUtc(data.ScheduledAt);
        if ((scheduledAt - ScheduledAt).Duration() <= PlanningLimits.SameInstantTolerance)
            scheduledAt = ScheduledAt;
        else if (scheduledAt < utcNow - PlanningLimits.MaxClockSkew)
            throw new ScheduledAtInPastException();
        SetData(data, scheduledAt, utcNow);
    }

    private void SetData(ReminderData data, DateTime scheduledAt, DateTime utcNow)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(data.Message);
        if (data.Status == ReminderStatus.Reviewed && Status != ReminderStatus.Reviewed) ReviewedAt = utcNow;
        RelatedRecordId = data.RelatedRecordId;
        Type = data.Type;
        Message = data.Message.Trim();
        ScheduledAt = scheduledAt;
        Status = data.Status;
    }

    private static DateTime AsUtc(DateTime instant) => instant.Kind switch
    {
        DateTimeKind.Utc => instant,
        DateTimeKind.Local => instant.ToUniversalTime(),
        _ => DateTime.SpecifyKind(instant, DateTimeKind.Utc)
    };
}

/// <summary>
///     The editable data of a reminder, shared by the create and update operations.
/// </summary>
/// <param name="RelatedRecordId">Appointment or exam that created it (<c>null</c> for a personal reminder).</param>
/// <param name="Type">Type of the reminder.</param>
/// <param name="Message">Text (required).</param>
/// <param name="ScheduledAt">UTC instant when it must be shown.</param>
/// <param name="Status">State of the reminder.</param>
public record ReminderData(
    int? RelatedRecordId,
    ReminderType Type,
    string Message,
    DateTime ScheduledAt,
    ReminderStatus Status);
