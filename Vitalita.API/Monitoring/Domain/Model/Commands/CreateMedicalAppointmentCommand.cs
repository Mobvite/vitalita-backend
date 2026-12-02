using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Commands;

/// <summary>
///     Command to register a medical appointment.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult of the record.</param>
/// <param name="Data">The record data.</param>
public record CreateMedicalAppointmentCommand(Requester Requester, int OlderAdultId, MedicalAppointmentData Data);
