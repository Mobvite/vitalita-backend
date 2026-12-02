using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Commands;

/// <summary>
///     Command to record an emergency report.
/// </summary>
/// <param name="Requester">The authenticated user (the author).</param>
/// <param name="OlderAdultId">Older adult of the report.</param>
/// <param name="Status">State of the report (any status).</param>
/// <param name="FileUrl">Stored file, empty or null for no file.</param>
public record CreateEmergencyReportCommand(Requester Requester, int OlderAdultId, EmergencyReportStatus Status,
    string? FileUrl);
