using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Commands;

/// <summary>
///     Command to link a stored file to a medical exam.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="ExamId">Medical exam (Monitoring).</param>
/// <param name="AssetId">Stored file of the same older adult.</param>
/// <param name="Description">Short description.</param>
public record CreateExamEvidenceCommand(Requester Requester, int ExamId, int AssetId, string? Description);
