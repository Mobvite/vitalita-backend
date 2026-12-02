using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Commands;

/// <summary>
///     Command to replace a reminder (also to review, cancel or reschedule it).
/// </summary>
/// <param name="Id">Reminder identifier.</param>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult sent by the client; it must be the current one.</param>
/// <param name="Data">The new data.</param>
public record UpdateReminderCommand(int Id, Requester Requester, int OlderAdultId, ReminderData Data);
