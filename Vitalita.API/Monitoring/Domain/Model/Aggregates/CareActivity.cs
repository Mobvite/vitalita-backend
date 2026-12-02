using Vitalita.API.Monitoring.Domain.Model.Exceptions;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model;

namespace Vitalita.API.Monitoring.Domain.Model.Aggregates;

/// <summary>
///     Care activity: a therapy, care action or patient note of the older adult (US20).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description><see cref="RecordedByUserId" /> is the author (from the token) and never changes.</description></item>
///         <item><description>The description is required; the instant of the activity cannot be in the future.</description></item>
///         <item><description>There is no delete and the older adult never changes.</description></item>
///     </list>
/// </remarks>
public class CareActivity : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected CareActivity()
    {
        Description = string.Empty;
    }

    /// <summary>
    ///     Records a care activity.
    /// </summary>
    /// <param name="olderAdultId">Older adult of the activity.</param>
    /// <param name="recordedByUserId">IAM user that records it.</param>
    /// <param name="data">The activity data.</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an identifier is not positive.</exception>
    /// <exception cref="ArgumentException">Thrown when the description is empty.</exception>
    /// <exception cref="InstantInFutureException">Thrown when the activity instant is in the future.</exception>
    public CareActivity(int olderAdultId, int recordedByUserId, CareActivityData data, DateTime utcNow) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(recordedByUserId);
        OlderAdultId = olderAdultId;
        RecordedByUserId = recordedByUserId;
        SetData(data, utcNow);
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the older adult of the activity.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the IAM user that recorded the activity.</summary>
    public int RecordedByUserId { get; private set; }

    /// <summary>Gets the category of the activity.</summary>
    public CareActivityType ActivityType { get; private set; }

    /// <summary>Gets what happened.</summary>
    public string Description { get; private set; }

    /// <summary>Gets the UTC instant of the activity.</summary>
    public DateTime PerformedAt { get; private set; }

    /// <summary>Gets a value indicating whether the activity was done.</summary>
    public bool Completed { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Replaces the activity data. The author is kept.
    /// </summary>
    /// <param name="olderAdultId">The older adult sent by the client; it must be the current one.</param>
    /// <param name="data">The new data.</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="OlderAdultChangeNotAllowedException">Thrown when the older adult is another one.</exception>
    /// <exception cref="InstantInFutureException">Thrown when the activity instant is in the future.</exception>
    public void Update(int olderAdultId, CareActivityData data, DateTime utcNow)
    {
        if (olderAdultId != OlderAdultId) throw new OlderAdultChangeNotAllowedException();
        SetData(data, utcNow);
    }

    private void SetData(CareActivityData data, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(data.Description);
        PerformedAt = RecordedInstant.Validate(data.PerformedAt, utcNow);
        ActivityType = data.ActivityType;
        Description = data.Description.Trim();
        Completed = data.Completed;
    }
}

/// <summary>
///     The editable data of a care activity, shared by the create and update operations.
/// </summary>
/// <param name="ActivityType">Category of the activity.</param>
/// <param name="Description">What happened (required).</param>
/// <param name="PerformedAt">UTC instant of the activity (not in the future).</param>
/// <param name="Completed">Whether the activity was done.</param>
public record CareActivityData(
    CareActivityType ActivityType,
    string Description,
    DateTime PerformedAt,
    bool Completed);
