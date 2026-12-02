using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Queries;

/// <summary>
///     Query to list every reminder (administrators only).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Status">Optional filter by status.</param>
/// <param name="Type">Optional filter by type.</param>
public record GetAllRemindersQuery(Requester Requester, ReminderStatus? Status, ReminderType? Type);
