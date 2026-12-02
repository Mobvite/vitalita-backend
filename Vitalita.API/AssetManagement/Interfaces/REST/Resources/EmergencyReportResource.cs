using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Resources;

/// <summary>
///     Record of a generated emergency summary.
/// </summary>
/// <param name="Id">Report identifier.</param>
/// <param name="OlderAdultId">Older adult of the report.</param>
/// <param name="GeneratedByUserId">IAM user that generated it (from the token).</param>
/// <param name="GeneratedAt">UTC instant of the generation (set by the server).</param>
/// <param name="FileUrl">Stored file (empty when the PDF was only downloaded).</param>
/// <param name="Status">State of the report.</param>
public record EmergencyReportResource(
    int Id,
    int OlderAdultId,
    int GeneratedByUserId,
    DateTime GeneratedAt,
    string FileUrl,
    EmergencyReportStatus Status);
