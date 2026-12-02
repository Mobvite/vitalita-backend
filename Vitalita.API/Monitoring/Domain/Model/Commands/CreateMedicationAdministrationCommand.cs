using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Commands;

/// <summary>
///     Command to record a medication administration (a dose).
/// </summary>
/// <param name="Requester">The authenticated user (the author).</param>
/// <param name="OlderAdultId">Older adult that receives the dose.</param>
/// <param name="MedicationId">Medication of the dose (of the same older adult).</param>
/// <param name="Data">The administration data.</param>
public record CreateMedicationAdministrationCommand(
    Requester Requester,
    int OlderAdultId,
    int MedicationId,
    MedicationAdministrationData Data);
