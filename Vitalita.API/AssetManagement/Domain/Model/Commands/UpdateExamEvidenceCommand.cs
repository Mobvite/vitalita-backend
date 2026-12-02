using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Commands;

/// <summary>
///     Command to replace the description of an evidence.
/// </summary>
/// <param name="Id">Evidence identifier.</param>
/// <param name="Requester">The authenticated user.</param>
/// <param name="ExamId">Exam sent by the client; it must be the current one.</param>
/// <param name="AssetId">File sent by the client; it must be the current one.</param>
/// <param name="Description">The new description.</param>
public record UpdateExamEvidenceCommand(int Id, Requester Requester, int ExamId, int AssetId, string? Description);
