using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Commands;

/// <summary>
///     Command to create a reminder.
/// </summary>
/// <param name="Requester">The authenticated user (the author and receiver).</param>
/// <param name="OlderAdultId">Older adult of the reminder.</param>
/// <param name="Data">The reminder data.</param>
public record CreateReminderCommand(Requester Requester, int OlderAdultId, ReminderData Data);
