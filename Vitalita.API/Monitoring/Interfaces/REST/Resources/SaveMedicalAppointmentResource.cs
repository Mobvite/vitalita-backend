using System.ComponentModel.DataAnnotations;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST</c> and <c>PUT</c> <c>/medical-appointments</c>. Other fields sent by the client (such as <c>id</c> or
///     <c>recordedByUserId</c>) are ignored.
/// </summary>
/// <param name="OlderAdultId">Older adult of the appointment (required).</param>
/// <param name="Specialty">Medical specialty (required, up to 100 characters).</param>
/// <param name="ScheduledAt">UTC instant of the appointment (required; past or future).</param>
/// <param name="Status"><c>Scheduled</c>, <c>Completed</c> or <c>Cancelled</c> (required).</param>
/// <param name="DoctorName">Doctor name (up to 100 characters).</param>
/// <param name="Location">Clinic or hospital (up to 150 characters).</param>
/// <param name="Result">What the doctor said (up to 1000 characters).</param>
/// <param name="Observations">Indications after the visit (up to 1000 characters).</param>
public record SaveMedicalAppointmentResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? OlderAdultId,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(MonitoringLimits.SpecialtyMaxLength, ErrorMessage = "SpecialtyLength")]
    string Specialty,
    [Required(ErrorMessage = "RequiredField")]
    DateTime? ScheduledAt,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(AppointmentStatus.Scheduled), nameof(AppointmentStatus.Completed),
        nameof(AppointmentStatus.Cancelled),
        ErrorMessage = "InvalidAppointmentStatus")]
    string Status,
    [StringLength(MonitoringLimits.DoctorNameMaxLength, ErrorMessage = "DoctorNameLength")]
    string? DoctorName = null,
    [StringLength(MonitoringLimits.LocationMaxLength, ErrorMessage = "LocationLength")]
    string? Location = null,
    [StringLength(MonitoringLimits.ResultMaxLength, ErrorMessage = "AppointmentResultLength")]
    string? Result = null,
    [StringLength(MonitoringLimits.ObservationsMaxLength, ErrorMessage = "ObservationsLength")]
    string? Observations = null);
