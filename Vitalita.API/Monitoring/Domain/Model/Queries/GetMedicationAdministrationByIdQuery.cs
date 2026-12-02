using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to get a medication administration by identifier.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Record identifier.</param>
public record GetMedicationAdministrationByIdQuery(Requester Requester, int Id);
