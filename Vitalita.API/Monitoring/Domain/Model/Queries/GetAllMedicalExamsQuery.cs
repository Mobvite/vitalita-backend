using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to list every medical exam (administrators only).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Category">Optional filter by category.</param>
/// <param name="Status">Optional filter by status.</param>
public record GetAllMedicalExamsQuery(Requester Requester, ExamCategory? Category, ExamStatus? Status);
