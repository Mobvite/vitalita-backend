using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to get an emergency report by identifier.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Report identifier.</param>
public record GetEmergencyReportByIdQuery(Requester Requester, int Id);
