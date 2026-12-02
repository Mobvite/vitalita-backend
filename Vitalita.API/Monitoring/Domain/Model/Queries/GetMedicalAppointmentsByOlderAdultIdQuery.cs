using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to list the medical appointments of an older adult.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult identifier.</param>
/// <param name="Status">Optional filter by status.</param>
public record GetMedicalAppointmentsByOlderAdultIdQuery(Requester Requester, int OlderAdultId,
    AppointmentStatus? Status);
