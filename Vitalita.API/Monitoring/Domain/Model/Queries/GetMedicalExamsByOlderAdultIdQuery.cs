using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to list the medical exams of an older adult.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult identifier.</param>
/// <param name="Category">Optional filter by category.</param>
/// <param name="Status">Optional filter by status.</param>
public record GetMedicalExamsByOlderAdultIdQuery(Requester Requester, int OlderAdultId, ExamCategory? Category,
    ExamStatus? Status);
