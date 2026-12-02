using System.ComponentModel.DataAnnotations;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST</c> and <c>PUT</c> <c>/medical-exams</c>. Other fields sent by the client (such as <c>id</c> or
///     <c>recordedByUserId</c>) are ignored.
/// </summary>
/// <param name="OlderAdultId">Older adult of the exam (required).</param>
/// <param name="ExamType">Name of the exam (required, up to 100 characters).</param>
/// <param name="Category"><c>Laboratory</c>, <c>MedicalImaging</c> or <c>Report</c> (required).</param>
/// <param name="PerformedAt">UTC instant of the exam (required; a requested exam can be in the future).</param>
/// <param name="Status"><c>Requested</c>, <c>PendingResult</c> or <c>Completed</c> (required).</param>
/// <param name="ResultSummary">Summary of the result (up to 1000 characters; required when completed).</param>
public record SaveMedicalExamResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? OlderAdultId,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(MonitoringLimits.ExamTypeMaxLength, ErrorMessage = "ExamTypeLength")]
    string ExamType,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(ExamCategory.Laboratory), nameof(ExamCategory.MedicalImaging), nameof(ExamCategory.Report),
        ErrorMessage = "InvalidExamCategory")]
    string Category,
    [Required(ErrorMessage = "RequiredField")]
    DateTime? PerformedAt,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(ExamStatus.Requested), nameof(ExamStatus.PendingResult), nameof(ExamStatus.Completed),
        ErrorMessage = "InvalidExamStatus")]
    string Status,
    [StringLength(MonitoringLimits.ResultMaxLength, ErrorMessage = "ResultSummaryLength")]
    string? ResultSummary = null);
