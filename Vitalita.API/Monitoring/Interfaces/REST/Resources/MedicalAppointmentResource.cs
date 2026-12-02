using Vitalita.API.Monitoring.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Resources;

/// <summary>
///     Medical appointment of an older adult.
/// </summary>
/// <param name="Id">Appointment identifier.</param>
/// <param name="OlderAdultId">Older adult of the appointment.</param>
/// <param name="Specialty">Medical specialty.</param>
/// <param name="DoctorName">Doctor name (may be empty).</param>
/// <param name="Location">Clinic or hospital (may be empty).</param>
/// <param name="ScheduledAt">UTC instant of the appointment.</param>
/// <param name="Status">State of the appointment.</param>
/// <param name="Result">What the doctor said (may be empty).</param>
/// <param name="Observations">Indications after the visit (may be empty).</param>
public record MedicalAppointmentResource(
    int Id,
    int OlderAdultId,
    string Specialty,
    string DoctorName,
    string Location,
    DateTime ScheduledAt,
    AppointmentStatus Status,
    string Result,
    string Observations);
