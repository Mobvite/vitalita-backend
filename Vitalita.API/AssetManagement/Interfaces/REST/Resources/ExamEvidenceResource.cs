namespace Vitalita.API.AssetManagement.Interfaces.REST.Resources;

/// <summary>
///     Link between a stored file and the medical exam it proves.
/// </summary>
/// <param name="Id">Evidence identifier.</param>
/// <param name="ExamId">Medical exam.</param>
/// <param name="AssetId">Stored file.</param>
/// <param name="Description">Short description (may be empty).</param>
public record ExamEvidenceResource(int Id, int ExamId, int AssetId, string Description);
