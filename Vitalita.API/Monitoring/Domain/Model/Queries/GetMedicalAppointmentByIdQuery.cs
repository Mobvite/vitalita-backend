using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to get a medical appointment by identifier.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Record identifier.</param>
public record GetMedicalAppointmentByIdQuery(Requester Requester, int Id);
