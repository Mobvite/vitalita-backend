using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to list the evidences of several exams; the ones the requester cannot read are left out.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="ExamIds">Medical exam identifiers.</param>
public record GetExamEvidencesByExamIdsQuery(Requester Requester, IReadOnlyList<int> ExamIds);
