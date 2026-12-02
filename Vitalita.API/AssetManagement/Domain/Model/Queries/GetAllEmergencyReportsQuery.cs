using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to list every emergency report (administrators only).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Status">Optional filter by status.</param>
public record GetAllEmergencyReportsQuery(Requester Requester, EmergencyReportStatus? Status);
