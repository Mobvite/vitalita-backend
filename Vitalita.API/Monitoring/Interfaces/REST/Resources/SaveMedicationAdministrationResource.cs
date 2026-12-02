using System.ComponentModel.DataAnnotations;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST</c> and <c>PUT</c> <c>/medication-administrations</c>. Other fields sent by the client (such as <c>id</c> or
///     <c>recordedByUserId</c>) are ignored.
/// </summary>
/// <param name="MedicationId">Medication of the dose (required); it must belong to the same older adult.</param>
/// <param name="OlderAdultId">Older adult that receives the dose (required).</param>
/// <param name="ScheduledTime">Scheduled wall-clock time <c>HH:mm</c> (required).</param>
/// <param name="AdministeredAt">UTC instant of the administration (required, not in the future).</param>
/// <param name="Status"><c>Pending</c>, <c>Administered</c> or <c>Skipped</c> (required).</param>
/// <param name="DosageGiven">Dose given (up to 50 characters).</param>
public record SaveMedicationAdministrationResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? MedicationId,
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? OlderAdultId,
    [Required(ErrorMessage = "RequiredField")]
    [RegularExpression(MonitoringLimits.ScheduleTimePattern, ErrorMessage = "ScheduledTimeFormat")]
    string ScheduledTime,
    [Required(ErrorMessage = "RequiredField")]
    DateTime? AdministeredAt,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(AdministrationStatus.Pending), nameof(AdministrationStatus.Administered),
        nameof(AdministrationStatus.Skipped),
        ErrorMessage = "InvalidAdministrationStatus")]
    string Status,
    [StringLength(MonitoringLimits.DosageMaxLength, ErrorMessage = "DosageLength")]
    string? DosageGiven = null);
