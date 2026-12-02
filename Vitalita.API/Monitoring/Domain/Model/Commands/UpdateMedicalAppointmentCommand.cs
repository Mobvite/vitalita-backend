using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Commands;

/// <summary>
///     Command to replace a medical appointment (also to complete or cancel it).
/// </summary>
/// <param name="Id">Record identifier.</param>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult sent by the client; it must be the current one.</param>
/// <param name="Data">The new data.</param>
public record UpdateMedicalAppointmentCommand(int Id, Requester Requester, int OlderAdultId,
    MedicalAppointmentData Data);
