using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to list every evidence (administrators only).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
public record GetAllExamEvidencesQuery(Requester Requester);
