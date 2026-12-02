using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Commands;

/// <summary>
///     Command to replace a medication administration (for example to mark a dose as skipped).
/// </summary>
/// <param name="Id">Administration identifier.</param>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult sent by the client; it must be the current one.</param>
/// <param name="MedicationId">Medication sent by the client; it must be the current one.</param>
/// <param name="Data">The new data.</param>
public record UpdateMedicationAdministrationCommand(
    int Id,
    Requester Requester,
    int OlderAdultId,
    int MedicationId,
    MedicationAdministrationData Data);
