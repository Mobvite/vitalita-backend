using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to list every medication administration (administrators only).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="MedicationId">Optional filter by medication.</param>
public record GetAllMedicationAdministrationsQuery(Requester Requester, int? MedicationId);
