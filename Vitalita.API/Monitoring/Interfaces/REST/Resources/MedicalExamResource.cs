using Vitalita.API.Monitoring.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Resources;

/// <summary>
///     Medical exam of an older adult.
/// </summary>
/// <param name="Id">Exam identifier.</param>
/// <param name="OlderAdultId">Older adult of the exam.</param>
/// <param name="ExamType">Name of the exam.</param>
/// <param name="Category">Category of the exam.</param>
/// <param name="PerformedAt">UTC instant of the exam.</param>
/// <param name="ResultSummary">Summary of the result (may be empty while pending).</param>
/// <param name="Status">State of the exam.</param>
public record MedicalExamResource(
    int Id,
    int OlderAdultId,
    string ExamType,
    ExamCategory Category,
    DateTime PerformedAt,
    string ResultSummary,
    ExamStatus Status);
