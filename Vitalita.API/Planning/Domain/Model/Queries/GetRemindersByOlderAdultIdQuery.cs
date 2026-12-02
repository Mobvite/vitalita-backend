using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Queries;

/// <summary>
///     Query to list the reminders of an older adult.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult identifier.</param>
/// <param name="Status">Optional filter by status.</param>
/// <param name="Type">Optional filter by type.</param>
public record GetRemindersByOlderAdultIdQuery(Requester Requester, int OlderAdultId, ReminderStatus? Status,
    ReminderType? Type);
