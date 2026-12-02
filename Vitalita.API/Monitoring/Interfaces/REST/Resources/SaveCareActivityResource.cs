using System.ComponentModel.DataAnnotations;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST</c> and <c>PUT</c> <c>/care-activities</c>. Other fields sent by the client (such as <c>id</c> or
///     <c>recordedByUserId</c>) are ignored.
/// </summary>
/// <param name="OlderAdultId">Older adult of the activity (required).</param>
/// <param name="ActivityType"><c>Observation</c>, <c>Medication</c>, <c>Feeding</c>, <c>Symptom</c> or <c>Therapy</c> (required).</param>
/// <param name="Description">What happened (required, 3 to 1000 characters).</param>
/// <param name="PerformedAt">UTC instant of the activity (required, not in the future).</param>
/// <param name="Completed"><c>true</c> by default: the activity was done.</param>
public record SaveCareActivityResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? OlderAdultId,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(CareActivityType.Observation), nameof(CareActivityType.Medication),
        nameof(CareActivityType.Feeding), nameof(CareActivityType.Symptom), nameof(CareActivityType.Therapy),
        ErrorMessage = "InvalidCareActivityType")]
    string ActivityType,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(MonitoringLimits.DescriptionMaxLength, MinimumLength = MonitoringLimits.DescriptionMinLength,
        ErrorMessage = "CareActivityDescriptionLength")]
    string Description,
    [Required(ErrorMessage = "RequiredField")]
    DateTime? PerformedAt,
    bool? Completed = null);
