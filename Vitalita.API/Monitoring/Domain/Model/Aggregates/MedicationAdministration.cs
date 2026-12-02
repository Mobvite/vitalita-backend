using Vitalita.API.Monitoring.Domain.Model.Exceptions;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model;
using Vitalita.API.Shared.Domain.Services;

namespace Vitalita.API.Monitoring.Domain.Model.Aggregates;

/// <summary>
///     Medication administration: the record of a scheduled dose of a medication (US15).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description><see cref="RecordedByUserId" /> is the author (from the token) and never changes.</description></item>
///         <item><description>The scheduled time is a wall-clock <c>HH:mm</c> value; the administration instant cannot be in the future.</description></item>
///         <item><description>The same dose (medication, scheduled time and Peru day) is registered once; the application service checks it.</description></item>
///         <item><description>The older adult and the medication of an administration never change.</description></item>
///     </list>
/// </remarks>
public class MedicationAdministration : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected MedicationAdministration()
    {
        ScheduledTime = DosageGiven = string.Empty;
    }

    /// <summary>
    ///     Records a medication administration.
    /// </summary>
    /// <param name="olderAdultId">Older adult that receives the dose.</param>
    /// <param name="medicationId">Medication of the dose (of the same older adult).</param>
    /// <param name="recordedByUserId">IAM user that records it.</param>
    /// <param name="data">The administration data.</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an identifier is not positive.</exception>
    /// <exception cref="InvalidScheduledTimeException">Thrown when the scheduled time is not <c>HH:mm</c>.</exception>
    /// <exception cref="InstantInFutureException">Thrown when the administration instant is in the future.</exception>
    public MedicationAdministration(int olderAdultId, int medicationId, int recordedByUserId,
        MedicationAdministrationData data, DateTime utcNow) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(medicationId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(recordedByUserId);
        OlderAdultId = olderAdultId;
        MedicationId = medicationId;
        RecordedByUserId = recordedByUserId;
        SetData(data, utcNow);
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the medication of the dose.</summary>
    public int MedicationId { get; private set; }

    /// <summary>Gets the older adult that receives the dose.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the IAM user that recorded the administration.</summary>
    public int RecordedByUserId { get; private set; }

    /// <summary>Gets the scheduled wall-clock time of the dose (<c>HH:mm</c>).</summary>
    public string ScheduledTime { get; private set; }

    /// <summary>Gets the UTC instant of the administration.</summary>
    public DateTime AdministeredAt { get; private set; }

    /// <summary>Gets the dose given (may be empty).</summary>
    public string DosageGiven { get; private set; }

    /// <summary>Gets the state of the dose.</summary>
    public AdministrationStatus Status { get; private set; }

    /// <summary>Gets the Peru calendar day of the administration, used to detect a duplicated dose.</summary>
    public DateOnly AdministeredOn => PeruTime.DateOf(AdministeredAt);

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Replaces the administration data. The author is kept.
    /// </summary>
    /// <param name="olderAdultId">The older adult sent by the client; it must be the current one.</param>
    /// <param name="medicationId">The medication sent by the client; it must be the current one.</param>
    /// <param name="data">The new data.</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="OlderAdultChangeNotAllowedException">Thrown when the older adult is another one.</exception>
    /// <exception cref="MedicationChangeNotAllowedException">Thrown when the medication is another one.</exception>
    /// <exception cref="InvalidScheduledTimeException">Thrown when the scheduled time is not <c>HH:mm</c>.</exception>
    /// <exception cref="InstantInFutureException">Thrown when the administration instant is in the future.</exception>
    public void Update(int olderAdultId, int medicationId, MedicationAdministrationData data, DateTime utcNow)
    {
        if (olderAdultId != OlderAdultId) throw new OlderAdultChangeNotAllowedException();
        if (medicationId != MedicationId) throw new MedicationChangeNotAllowedException();
        SetData(data, utcNow);
    }

    /// <summary>
    ///     Checks whether another administration is the same dose: same medication, scheduled time and Peru day.
    /// </summary>
    /// <param name="other">The other administration.</param>
    /// <returns><c>true</c> when both records are the same dose.</returns>
    public bool IsSameDoseAs(MedicationAdministration other) =>
        other.MedicationId == MedicationId && other.ScheduledTime == ScheduledTime &&
        other.AdministeredOn == AdministeredOn;

    private void SetData(MedicationAdministrationData data, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(data);
        var time = data.ScheduledTime?.Trim();
        if (!ScheduleTimes.IsValid(time)) throw new InvalidScheduledTimeException();
        AdministeredAt = RecordedInstant.Validate(data.AdministeredAt, utcNow);
        ScheduledTime = time!;
        DosageGiven = data.DosageGiven?.Trim() ?? string.Empty;
        Status = data.Status;
    }
}

/// <summary>
///     The editable data of a medication administration, shared by the create and update operations.
/// </summary>
/// <param name="ScheduledTime">Scheduled wall-clock time (<c>HH:mm</c>).</param>
/// <param name="AdministeredAt">UTC instant of the administration (not in the future).</param>
/// <param name="DosageGiven">Dose given.</param>
/// <param name="Status">State of the dose.</param>
public record MedicationAdministrationData(
    string ScheduledTime,
    DateTime AdministeredAt,
    string? DosageGiven,
    AdministrationStatus Status);
