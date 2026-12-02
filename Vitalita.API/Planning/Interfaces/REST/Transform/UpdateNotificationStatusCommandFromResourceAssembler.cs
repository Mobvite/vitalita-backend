using Vitalita.API.Planning.Domain.Model.Commands;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Planning.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="UpdateNotificationResource" /> into a <see cref="UpdateNotificationStatusCommand" />.
/// </summary>
public static class UpdateNotificationStatusCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="id">Notification identifier (from the route).</param>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static UpdateNotificationStatusCommand ToCommandFromResource(int id, Requester requester,
        UpdateNotificationResource resource) =>
        new(id, requester, Enum.Parse<NotificationStatus>(resource.Status));
}
