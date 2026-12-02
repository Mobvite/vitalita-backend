using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Commands;

/// <summary>
///     Command to update the state and the file of an emergency report.
/// </summary>
/// <param name="Id">Report identifier.</param>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult sent by the client; it must be the current one.</param>
/// <param name="Status">The new state.</param>
/// <param name="FileUrl">Stored file, empty or null for no file.</param>
public record UpdateEmergencyReportCommand(int Id, Requester Requester, int OlderAdultId, EmergencyReportStatus Status,
    string? FileUrl);
