using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to list the emergency reports of an older adult.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult identifier.</param>
/// <param name="Status">Optional filter by status.</param>
public record GetEmergencyReportsByOlderAdultIdQuery(Requester Requester, int OlderAdultId,
    EmergencyReportStatus? Status);
