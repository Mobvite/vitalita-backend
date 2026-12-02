using Vitalita.API.Monitoring.Domain.Model.Exceptions;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model;

namespace Vitalita.API.Monitoring.Domain.Model.Aggregates;

/// <summary>
///     Medical appointment aggregate root: a visit of the older adult and its result (US16, US17).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>The specialty and the scheduled instant are required; the instant can be past or future.</description></item>
///         <item><description>Only a <see cref="AppointmentStatus.Scheduled" /> appointment changes its status; Completed and Cancelled are final.</description></item>
///         <item><description>The result and the observations of a completed appointment can still be corrected.</description></item>
///         <item><description>There is no delete (an appointment is cancelled) and the older adult never changes.</description></item>
///     </list>
/// </remarks>
public class MedicalAppointment : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected MedicalAppointment()
    {
        Specialty = DoctorName = Location = Result = Observations = string.Empty;
    }

    /// <summary>
    ///     Registers a medical appointment.
    /// </summary>
    /// <param name="olderAdultId">Older adult of the appointment.</param>
    /// <param name="data">The appointment data.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="olderAdultId" /> is not positive.</exception>
    /// <exception cref="ArgumentException">Thrown when the specialty is missing.</exception>
    public MedicalAppointment(int olderAdultId, MedicalAppointmentData data) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        OlderAdultId = olderAdultId;
        SetData(data);
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the older adult of the appointment.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the medical specialty.</summary>
    public string Specialty { get; private set; }

    /// <summary>Gets the doctor name (may be empty).</summary>
    public string DoctorName { get; private set; }

    /// <summary>Gets the clinic or hospital (may be empty).</summary>
    public string Location { get; private set; }

    /// <summary>Gets the UTC instant of the appointment.</summary>
    public DateTime ScheduledAt { get; private set; }

    /// <summary>Gets the state of the appointment.</summary>
    public AppointmentStatus Status { get; private set; }

    /// <summary>Gets what the doctor said (may be empty).</summary>
    public string Result { get; private set; }

    /// <summary>Gets the indications after the visit (may be empty).</summary>
    public string Observations { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Replaces the appointment data (also to complete or cancel it).
    /// </summary>
    /// <param name="olderAdultId">The older adult sent by the client; it must be the current one.</param>
    /// <param name="data">The new data.</param>
    /// <exception cref="OlderAdultChangeNotAllowedException">Thrown when the older adult is another one.</exception>
    /// <exception cref="StatusTransitionNotAllowedException">
    ///     Thrown when a completed or cancelled appointment changes its status.
    /// </exception>
    public void Update(int olderAdultId, MedicalAppointmentData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (olderAdultId != OlderAdultId) throw new OlderAdultChangeNotAllowedException();
        if (Status != AppointmentStatus.Scheduled && data.Status != Status)
            throw new StatusTransitionNotAllowedException(Status.ToString(), data.Status.ToString());
        SetData(data);
    }

    private void SetData(MedicalAppointmentData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(data.Specialty);
        Specialty = data.Specialty.Trim();
        DoctorName = data.DoctorName?.Trim() ?? string.Empty;
        Location = data.Location?.Trim() ?? string.Empty;
        ScheduledAt = RecordedInstant.AsUtc(data.ScheduledAt);
        Status = data.Status;
        Result = data.Result?.Trim() ?? string.Empty;
        Observations = data.Observations?.Trim() ?? string.Empty;
    }
}

/// <summary>
///     The editable data of a medical appointment, shared by the create and update operations.
/// </summary>
/// <param name="Specialty">Medical specialty (required).</param>
/// <param name="DoctorName">Doctor name.</param>
/// <param name="Location">Clinic or hospital.</param>
/// <param name="ScheduledAt">UTC instant of the appointment (past or future).</param>
/// <param name="Status">State of the appointment.</param>
/// <param name="Result">What the doctor said.</param>
/// <param name="Observations">Indications after the visit.</param>
public record MedicalAppointmentData(
    string Specialty,
    string? DoctorName,
    string? Location,
    DateTime ScheduledAt,
    AppointmentStatus Status,
    string? Result,
    string? Observations);
