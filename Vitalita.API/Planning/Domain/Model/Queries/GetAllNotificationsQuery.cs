using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Queries;

/// <summary>
///     Query to list every notification (administrators only).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Status">Optional filter by status.</param>
public record GetAllNotificationsQuery(Requester Requester, NotificationStatus? Status);
