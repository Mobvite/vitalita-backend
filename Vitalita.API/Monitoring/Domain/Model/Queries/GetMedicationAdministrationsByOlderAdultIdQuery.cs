using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to list the medication administrations of an older adult.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult identifier.</param>
/// <param name="MedicationId">Optional filter by medication.</param>
public record GetMedicationAdministrationsByOlderAdultIdQuery(Requester Requester, int OlderAdultId, int? MedicationId);
