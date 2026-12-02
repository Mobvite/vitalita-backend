using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Domain.Model.Queries;

/// <summary>
///     Query to get a notification by identifier.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Notification identifier.</param>
public record GetNotificationByIdQuery(Requester Requester, int Id);
