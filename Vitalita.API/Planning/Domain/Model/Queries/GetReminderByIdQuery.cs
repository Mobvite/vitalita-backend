using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Queries;

/// <summary>
///     Query to get a reminder by identifier.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Reminder identifier.</param>
public record GetReminderByIdQuery(Requester Requester, int Id);
