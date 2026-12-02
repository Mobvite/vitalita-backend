using Vitalita.API.Monitoring.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Resources;

/// <summary>
///     Medication administration of an older adult.
/// </summary>
/// <param name="Id">Administration identifier.</param>
/// <param name="MedicationId">Medication of the dose.</param>
/// <param name="OlderAdultId">Older adult that receives the dose.</param>
/// <param name="RecordedByUserId">IAM user that recorded it (from the token).</param>
/// <param name="ScheduledTime">Scheduled wall-clock time (<c>HH:mm</c>).</param>
/// <param name="AdministeredAt">UTC instant of the administration.</param>
/// <param name="DosageGiven">Dose given (may be empty).</param>
/// <param name="Status">State of the dose.</param>
public record MedicationAdministrationResource(
    int Id,
    int MedicationId,
    int OlderAdultId,
    int RecordedByUserId,
    string ScheduledTime,
    DateTime AdministeredAt,
    string DosageGiven,
    AdministrationStatus Status);
