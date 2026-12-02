using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to get an evidence by identifier.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Evidence identifier.</param>
public record GetExamEvidenceByIdQuery(Requester Requester, int Id);
